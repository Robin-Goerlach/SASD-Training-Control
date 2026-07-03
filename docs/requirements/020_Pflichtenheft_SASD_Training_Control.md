# Pflichtenheft: SASD-Training-Control

**Projektname:** SASD-Training-Control / SASD-Weiterbildungsverwaltung  
**Dokumenttyp:** Pflichtenheft  
**Version:** 0.1  
**Stand:** 2026-07-03  
**Ausgangsdokument:** Lastenheft `lastenheft_sasd_training_control.md`  
**Ziel:** Technische und organisatorische Umsetzung einer lokalen, erweiterbaren Weiterbildungs-, Kurs-, Wissens-, Link-, Skill- und Bewerbungsverwaltung für die SASD-GmbH

---

## 1. Zweck des Dokuments

Dieses Pflichtenheft beschreibt, wie das im Lastenheft definierte System **SASD-Training-Control** technisch, fachlich und organisatorisch umgesetzt werden soll.

Während das Lastenheft beschreibt, **was** das System leisten soll, beschreibt dieses Pflichtenheft:

- welche Funktionen konkret umgesetzt werden,
- welche Datenobjekte und Beziehungen verwendet werden,
- welche Oberflächen vorgesehen sind,
- welche technischen Entscheidungen für die erste Version getroffen werden,
- wie Import, Export, Backup, Suche, Filterung und Nachweise umgesetzt werden,
- wie Sicherheit, Datenschutz, Wartbarkeit und Testbarkeit berücksichtigt werden,
- welche Funktionen in Version 1 umgesetzt werden und welche später folgen.

Das Pflichtenheft ist bewusst praxisnah formuliert. Es soll als Grundlage für ein reales GitHub-Projekt dienen und so geschrieben sein, dass daraus Aufgaben, Issues, Commits, Tests und Dokumentation abgeleitet werden können.

---

## 2. Zielbild des Systems

SASD-Training-Control wird als kleines, lokales und später erweiterbares Verwaltungsprogramm entwickelt. Es dient nicht dazu, Lernende zu unterrichten oder Kurse auszuliefern. Es dient dazu, externe Weiterbildungen und Lernressourcen strukturiert zu verwalten.

Das System soll helfen, folgende Fragen zu beantworten:

- Welche Kurse, Bücher, Lernpfade, Dokumentationen und Videos habe ich gefunden?
- Welche davon sind für konkrete Bewerbungen relevant?
- Welche davon unterstützen konkrete SASD-Projekte?
- Welche Skills decken diese Kurse ab?
- Welche Skills fehlen mir für eine bestimmte Stelle?
- Welche Kurse habe ich begonnen, pausiert, abgeschlossen oder verworfen?
- Welche Zertifikate, Nachweise oder Screenshots liegen vor?
- Welche Lernnotizen, Links und weiterführenden Quellen gehören zu welchem Kurs?
- Welche Weiterbildung kann ich im Anschreiben, Lebenslauf oder Bewerbungsgespräch nennen?

Das System soll damit eine Brücke bilden zwischen:

- persönlicher Weiterbildung,
- technischer Wissensbasis,
- Skill-Management,
- Projektplanung,
- Bewerbungsstrategie,
- Nachweisverwaltung.

---

## 3. Grundsatzentscheidung für Version 1

### 3.1 Technische Leitentscheidung

Für Version 1 wird SASD-Training-Control als **lokale Desktop-Anwendung** umgesetzt.

Empfohlener Technologie-Stack:

| Bereich | Entscheidung für Version 1 |
|---|---|
| Anwendungstyp | Lokale Desktop-Anwendung |
| Primäre Plattform | Windows 10/11 |
| Programmiersprache | C# |
| Framework | .NET 8 |
| UI-Technologie | WPF mit bewusst einfachem MVVM-Ansatz |
| Datenbank | SQLite |
| Datenzugriff | Entity Framework Core oder bewusst schlanker Repository-Layer |
| Dateiablage | Lokaler Anwendungsdatenordner |
| Export | Markdown und CSV in Version 1, PDF später |
| Tests | Unit-Tests und Repository-/Service-Tests |
| Versionsverwaltung | Git / GitHub |

### 3.2 Begründung

Diese Entscheidung passt gut zum Projektziel, weil:

- eine lokale Lösung Datenschutz und Kontrolle vereinfacht,
- SQLite für eine Einzelperson oder kleine SASD-Struktur ausreichend ist,
- C#/.NET gut zu vorhandenen SASD-Projekten passt,
- WPF für Listen, Detailmasken, Tabs, Filter und Dashboards geeignet ist,
- keine Server-Infrastruktur benötigt wird,
- die Anwendung später trotzdem in Richtung Web, API oder Mehrbenutzerbetrieb erweitert werden kann.

### 3.3 Bewusste Nicht-Entscheidungen für Version 1

Folgende Varianten werden für Version 1 nicht gewählt:

- kein Moodle-ähnliches LMS,
- keine öffentliche Webplattform,
- keine Mandantenfähigkeit,
- keine Benutzerverwaltung mit Rollen und Rechten als Pflichtfunktion,
- keine Cloud-Abhängigkeit,
- keine automatische KI-Auswertung als Kernfunktion,
- keine Browser-Erweiterung als Startvoraussetzung,
- keine komplexe Kalender-/E-Mail-Integration.

---

## 4. Systemgrenzen und Abgrenzung

### 4.1 Das System ist

SASD-Training-Control ist:

- eine Weiterbildungsverwaltung,
- eine Kurs- und Ressourcenverwaltung,
- eine Skill- und Kompetenzübersicht,
- eine Link- und Nachweisverwaltung,
- eine projekt- und bewerbungsbezogene Lernplanung,
- eine persönliche Wissens- und Lernhistorie.

### 4.2 Das System ist nicht

SASD-Training-Control ist nicht:

- Moodle,
- ein LMS,
- eine Schulverwaltungssoftware,
- eine Prüfungsplattform,
- eine Kursverkaufsplattform,
- ein vollständiger Ersatz für Joplin, BookStack oder Linkwarden,
- ein vollständiger Ersatz für OpenProject oder Vikunja,
- ein Passwortmanager,
- ein CRM,
- ein Personalverwaltungssystem.

### 4.3 Verhältnis zu anderen Open-Source-Tools

Das System übernimmt ausgewählte Ideen aus bestehenden Open-Source-Programmen, ohne sie vollständig nachzubauen:

| Tool-Kategorie | Übernommene Idee | Umsetzung in SASD-Training-Control |
|---|---|---|
| Baserow / Grist | strukturierte Datentabellen, Relationen, Filter | eigene Kurs-, Skill-, Projekt- und Bewerbungsdatenbank |
| Linkwarden / Karakeep / linkding | Links sammeln, kommentieren, kategorisieren | Ressourcenverwaltung mit Status, Kommentar und Zuordnung |
| Joplin / TriliumNext | Markdown-Notizen, Wissensstruktur | Kursnotizen und Lernjournal |
| BookStack / Docmost | Wissensseiten und strukturierte Dokumentation | spätere Wissensseiten oder Markdown-Exporte |
| Vikunja / OpenProject | Aufgaben, Kanban, Fälligkeiten | einfache Lernaufgaben und Wiedervorlagen |
| AFFiNE / AppFlowy | Workspace-Ansatz | langfristige Inspiration, nicht MVP-Kern |

---

## 5. Benutzer und Rollen

### 5.1 Version-1-Rollenmodell

Version 1 wird als Einzelbenutzeranwendung umgesetzt. Es gibt technisch zunächst keine Anmeldung und keine Rechteverwaltung.

Fachlich wird trotzdem zwischen folgenden Sichtbarkeiten unterschieden:

| Sichtbarkeit | Bedeutung |
|---|---|
| Privat | nur für interne persönliche Notizen gedacht |
| Intern | für SASD-interne Dokumentation geeignet |
| Bewerbungsfähig | kann in Bewerbungsunterlagen oder Gesprächen verwendet werden |
| Öffentlich | unkritisch, z.B. öffentliche Kurslinks oder GitHub-Bezug |

Diese Sichtbarkeiten sind wichtig für Export und spätere Rollen.

### 5.2 Spätere Rollen

Die Datenstruktur soll spätere Rollen ermöglichen:

- Administrator / Eigentümer,
- Leser,
- Teammitglied,
- Bewerbungsansicht.

Diese Rollen werden in Version 1 noch nicht als Rechteprüfung umgesetzt, aber bei Datenmodell und Exportlogik berücksichtigt.

---

## 6. Qualitätsziele

### 6.1 Robustheit

Die Anwendung muss auch mit unvollständigen Daten umgehen können. Nicht jeder Kurs hat sofort Anbieter, Kosten, Zertifikat, Module oder Projektbezug.

### 6.2 Einfachheit

Die erste Version soll fachlich sauber, aber nicht überladen sein. Eine gute lokale Verwaltung ist wichtiger als eine große Plattform.

### 6.3 Nachvollziehbarkeit

Alle wichtigen Objekte sollen Erstellungsdatum, Änderungsdatum und optional Archivierungsstatus enthalten.

### 6.4 Datenportabilität

Daten dürfen nicht in einem proprietären Format gefangen sein. SQLite, CSV und Markdown-Exporte sind Pflicht.

### 6.5 Datenschutz

Das System kann persönliche Notizen, Bewerbungsnotizen und Nachweise enthalten. Deshalb sollen Daten lokal gespeichert werden und Exporte müssen private Inhalte ausblenden können.

### 6.6 Erweiterbarkeit

Die Architektur muss spätere Module erlauben, ohne die erste Version unnötig kompliziert zu machen.

---

## 7. Architekturübersicht

### 7.1 Schichtenmodell

Die Anwendung wird in logische Schichten aufgeteilt.

```mermaid
flowchart TD
    UI[WPF Benutzeroberfläche]
    APP[Application Services]
    DOMAIN[Domain Model]
    INFRA[Infrastructure]
    DB[(SQLite Datenbank)]
    FS[(Dateiablage)]
    EXPORT[Export-Generatoren]

    UI --> APP
    APP --> DOMAIN
    APP --> INFRA
    INFRA --> DB
    INFRA --> FS
    INFRA --> EXPORT
```

### 7.2 Projekte / Verzeichnisstruktur

Empfohlene Projektstruktur im Repository:

```text
SASD-Training-Control/
├── src/
│   ├── Sasd.TrainingControl.App/              # WPF-Anwendung
│   ├── Sasd.TrainingControl.Domain/           # Fachmodell, Enums, Regeln
│   ├── Sasd.TrainingControl.Application/      # Services, Use Cases
│   ├── Sasd.TrainingControl.Infrastructure/   # SQLite, Dateiablage, Export
│   └── Sasd.TrainingControl.Shared/           # Gemeinsame DTOs/Utilities, falls nötig
├── tests/
│   ├── Sasd.TrainingControl.Domain.Tests/
│   ├── Sasd.TrainingControl.Application.Tests/
│   └── Sasd.TrainingControl.Infrastructure.Tests/
├── docs/
│   ├── lastenheft/
│   ├── pflichtenheft/
│   ├── architecture/
│   ├── database/
│   ├── user-guide/
│   └── test/
├── samples/
│   ├── csv-import/
│   └── demo-data/
├── tools/
├── CHANGELOG.md
├── README.md
└── LICENSE
```

### 7.3 Verantwortlichkeiten der Schichten

| Schicht | Verantwortung |
|---|---|
| App/UI | Anzeigen, Eingabe, Navigation, Dialoge, Tabellen, Filter |
| Application | Use Cases wie Kurs anlegen, Kurs abschließen, Export erzeugen |
| Domain | Fachliche Objekte, Statuswerte, einfache Regeln und Validierung |
| Infrastructure | SQLite, Dateiablage, Import/Export, Backup, Linkprüfung |
| Tests | Absicherung der Regeln, Services und Datenpersistenz |

---

## 8. Datenhaltung

### 8.1 Speicherort

Die Anwendung speichert ihre Daten standardmäßig lokal im Benutzerprofil.

Empfohlene Struktur:

```text
%APPDATA%/SASD/TrainingControl/
├── data/
│   └── sasd-training-control.db
├── attachments/
│   ├── 2026/
│   │   └── <attachment-public-id>/
│   │       └── original-filename.pdf
├── exports/
├── backups/
├── logs/
└── settings.json
```

### 8.2 Datenbank

Als Datenbank wird SQLite verwendet.

Pflichtanforderungen:

- Datenbankdatei muss automatisch angelegt werden, wenn sie nicht existiert.
- Datenbankstruktur muss versioniert werden.
- Datenbankmigrationen müssen nachvollziehbar sein.
- Datenbankpfad muss später konfigurierbar sein.
- Vor strukturellen Migrationen soll optional ein Backup erstellt werden.

### 8.3 IDs und Nachvollziehbarkeit

Jede zentrale Tabelle enthält:

- interne numerische ID,
- öffentliche UUID/PublicId für Exporte und spätere Synchronisation,
- CreatedAt,
- UpdatedAt,
- ArchivedAt optional,
- IsArchived.

Begründung:

- numerische IDs sind einfach für SQLite und Relationen,
- UUIDs sind stabiler für Exporte, Importe und spätere externe Referenzen,
- Archivierung verhindert versehentliches hartes Löschen.

---

## 9. Zentrales Datenmodell

### 9.1 Übersicht der Kernobjekte

```mermaid
erDiagram
    Provider ||--o{ Course : offers
    Course ||--o{ CourseModule : contains
    Course ||--o{ Evidence : proves
    Course ||--o{ LearningTask : plans
    Course ||--o{ JournalEntry : documents
    Course }o--o{ Skill : covers
    Course }o--o{ Project : supports
    Course }o--o{ JobApplication : helps
    Course ||--o{ ResourceLink : references
    Course ||--o{ Note : notes
    Skill }o--o{ JobApplication : required_by
    Project ||--o{ ResourceLink : references
    JobApplication ||--o{ JobRequirement : contains
    Attachment ||--o{ Evidence : stored_as
```

### 9.2 Tabellenübersicht

| Tabelle | Zweck |
|---|---|
| `providers` | Anbieter wie O'Reilly, LinkedIn, Udemy, Hersteller, Bücherquellen |
| `courses` | Kurse, Lernpfade, Bücher, Dokumentationen, Workshops |
| `skills` | Kompetenzen wie Linux, C#, SQL, Security, DevOps |
| `projects` | SASD-Projekte oder Lernprojekte |
| `job_applications` | Bewerbungen, Stellen, Projektanfragen |
| `job_requirements` | Anforderungen einer Stelle oder Projektanfrage |
| `course_modules` | Kursstruktur, Module, Kapitel, Lektionen |
| `resource_links` | Links und Quellen |
| `notes` | Notizen, Kommentare, Zusammenfassungen |
| `evidences` | Zertifikate, Teilnahmebestätigungen, Screenshots |
| `attachments` | Metadaten zu gespeicherten Dateien |
| `learning_tasks` | Lernaufgaben, Fristen, Wiedervorlagen |
| `journal_entries` | Lernjournal und Tages-/Wochenreflexion |
| `tags` | freie Tags und Kategorien |
| `tag_assignments` | Zuordnung von Tags zu Objekten |
| `saved_views` | gespeicherte Filteransichten |
| `audit_log` | Änderungsprotokoll für wichtige Operationen |
| `app_settings` | Einstellungen |

---

## 10. Tabellen und Felder

### 10.1 Tabelle `providers`

Anbieter verwalten die Herkunft eines Kurses oder einer Lernressource.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| Name | Text | Ja | Anbietername, z.B. O'Reilly |
| ProviderType | Enum/Text | Ja | Plattform, Verlag, Hersteller, YouTube, GitHub, Buch, Intern |
| WebsiteUrl | Text | Nein | Haupt-URL des Anbieters |
| Description | Text | Nein | Beschreibung |
| QualityRating | Integer 1-5 | Nein | subjektive Qualitätsbewertung |
| PriceModel | Text | Nein | Abo, Einzelkauf, kostenlos, unbekannt |
| Notes | Text | Nein | interne Notizen |
| IsArchived | Boolean | Ja | Archivstatus |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.2 Tabelle `courses`

Der Kurs ist das zentrale Objekt.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| ProviderId | Integer/FK | Nein | Anbieter |
| Title | Text | Ja | Kurstitel |
| Subtitle | Text | Nein | Untertitel |
| Description | Text | Nein | Kurzbeschreibung |
| MainUrl | Text | Nein | Hauptlink |
| CourseType | Enum/Text | Ja | Onlinekurs, Buch, Lernpfad, Dokumentation, Workshop, Video, Eigenrecherche |
| Status | Enum/Text | Ja | Geplant, Begonnen, Pausiert, Abgeschlossen, Verworfen, Archiviert |
| Priority | Enum/Text | Ja | Niedrig, Normal, Hoch, Kritisch |
| Difficulty | Enum/Text | Nein | Grundlagen, Mittel, Fortgeschritten, Experte |
| Language | Text | Nein | z.B. Deutsch, Englisch |
| EstimatedHours | Decimal | Nein | geschätzter Aufwand |
| ActualHours | Decimal | Nein | tatsächlicher Aufwand |
| CostAmount | Decimal | Nein | Kosten |
| CostCurrency | Text | Nein | EUR, USD usw. |
| StartDate | Date | Nein | Beginn |
| PlannedEndDate | Date | Nein | geplantes Ende |
| CompletedDate | Date | Nein | Abschlussdatum |
| LastTouchedDate | Date | Nein | zuletzt bearbeitet |
| ContentVersionDate | Date/Text | Nein | Kursstand, falls bekannt |
| BenefitRating | Integer 1-5 | Nein | Nutzenbewertung |
| QualityRating | Integer 1-5 | Nein | Qualität |
| RelevanceRating | Integer 1-5 | Nein | persönliche Relevanz |
| Visibility | Enum/Text | Ja | Privat, Intern, Bewerbungsfähig, Öffentlich |
| Summary | Markdown/Text | Nein | eigene Zusammenfassung |
| InternalComment | Markdown/Text | Nein | interne Bewertung |
| IsOutdated | Boolean | Ja | Kurs veraltet? |
| IsArchived | Boolean | Ja | Archivstatus |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.3 Tabelle `skills`

Skills bilden fachliche Kompetenzen ab.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| Name | Text | Ja | Skillname |
| Category | Enum/Text | Nein | Betriebssystem, Entwicklung, Datenbank, Security, DevOps, KI, Soft Skill |
| Description | Text | Nein | Beschreibung |
| CurrentLevel | Integer 0-5 | Nein | subjektives aktuelles Niveau |
| TargetLevel | Integer 0-5 | Nein | Zielniveau |
| EvidenceLevel | Integer 0-5 | Nein | wie gut nachweisbar |
| IsCoreSkill | Boolean | Ja | Kernkompetenz? |
| IsArchived | Boolean | Ja | Archivstatus |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.4 Tabelle `projects`

Projekte stellen SASD-Projekte, Lernprojekte oder Portfolio-Vorhaben dar.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| Name | Text | Ja | Projektname |
| ShortName | Text | Nein | Kurzname |
| Description | Text | Nein | Beschreibung |
| RepositoryUrl | Text | Nein | GitHub-Repo |
| ProjectStatus | Enum/Text | Ja | Idee, Aktiv, Pausiert, Abgeschlossen, Archiviert |
| StrategicRelevance | Integer 1-5 | Nein | Bedeutung für SASD |
| Visibility | Enum/Text | Ja | Privat, Intern, Bewerbungsfähig, Öffentlich |
| Notes | Text | Nein | Notizen |
| IsArchived | Boolean | Ja | Archivstatus |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.5 Tabelle `job_applications`

Bewerbungen und Projektanfragen werden als eigene Objekte verwaltet.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| Title | Text | Ja | Stellen-/Projektbezeichnung |
| CompanyOrClient | Text | Nein | Firma / Kunde / Vermittler |
| SourceUrl | Text | Nein | Stellenanzeige / Projektlink |
| ApplicationType | Enum/Text | Nein | Festanstellung, Freelancer, Plan-B, Plan-C, Weiterbildungskontext |
| Status | Enum/Text | Ja | Interessant, Prüfen, Beworben, Gespräch, Abgesagt, Archiviert |
| Location | Text | Nein | Ort/Remote |
| ContactName | Text | Nein | Ansprechpartner |
| ContactEmail | Text | Nein | E-Mail, falls bekannt |
| SalaryOrRateInfo | Text | Nein | Gehalt/Stundensatz grob |
| Notes | Markdown/Text | Nein | interne Notizen |
| Visibility | Enum/Text | Ja | Privat, Intern, Bewerbungsfähig |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.6 Tabelle `job_requirements`

Anforderungen werden getrennt verwaltet, damit Skill-Gaps erkennbar werden.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| JobApplicationId | Integer/FK | Ja | zugehörige Bewerbung |
| SkillId | Integer/FK | Nein | verknüpfter Skill |
| RequirementText | Text | Ja | Originalanforderung oder eigene Formulierung |
| RequirementType | Enum/Text | Ja | Muss, Soll, Vorteil, Unklar |
| Importance | Integer 1-5 | Nein | Wichtigkeit |
| OwnFitLevel | Integer 0-5 | Nein | eigene Passung |
| EvidenceStatus | Enum/Text | Nein | Nicht nachweisbar, Teilweise, Gut, Stark |
| GapComment | Text | Nein | Kommentar zum Gap |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.7 Tabelle `course_modules`

Kursinhalte werden hierarchisch als Module, Kapitel oder Lektionen erfasst.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| CourseId | Integer/FK | Ja | zugehöriger Kurs |
| ParentModuleId | Integer/FK | Nein | übergeordnetes Modul |
| SortOrder | Integer | Ja | Reihenfolge |
| Title | Text | Ja | Titel |
| ModuleType | Enum/Text | Ja | Modul, Kapitel, Lektion, Übung, Prüfung, Abschnitt |
| Status | Enum/Text | Ja | Offen, In Arbeit, Erledigt, Übersprungen |
| EstimatedMinutes | Integer | Nein | geplanter Aufwand |
| ActualMinutes | Integer | Nein | tatsächlicher Aufwand |
| Summary | Markdown/Text | Nein | Zusammenfassung |
| OpenQuestions | Markdown/Text | Nein | offene Fragen |
| ExerciseNotes | Markdown/Text | Nein | Übungsnotizen |
| CompletedAt | DateTime | Nein | Abschluss |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.8 Tabelle `resource_links`

Ressourcenlinks bilden Kurslinks, weiterführende Links, GitHub-Repos, Herstellerdoku und Stellenanzeigen ab.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| Url | Text | Ja | URL |
| NormalizedUrl | Text | Ja | normalisierte URL zur Duplikaterkennung |
| Title | Text | Nein | Titel |
| Description | Text | Nein | Beschreibung |
| LinkType | Enum/Text | Ja | Kurs, Doku, GitHub, Artikel, Video, PDF, Stellenanzeige, Tool, Sonstiges |
| Status | Enum/Text | Ja | Neu, Prüfen, Gelesen, Wichtig, Veraltet, Defekt, Archiviert |
| Importance | Integer 1-5 | Nein | Wichtigkeit |
| Comment | Markdown/Text | Nein | Kommentar |
| LastCheckedAt | DateTime | Nein | letzte Prüfung |
| LastHttpStatus | Integer | Nein | letzter HTTP-Status |
| ArchiveStatus | Enum/Text | Nein | Nicht archiviert, Extern archiviert, Lokal gesichert, Nicht möglich |
| Visibility | Enum/Text | Ja | Privat, Intern, Bewerbungsfähig, Öffentlich |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

Da Links mehreren Objekten zugeordnet werden können, werden zusätzliche Zuordnungstabellen verwendet:

- `course_resource_links`
- `module_resource_links`
- `project_resource_links`
- `application_resource_links`
- `skill_resource_links`

### 10.9 Tabelle `notes`

Notizen speichern Kommentare, Zusammenfassungen und persönliche Einschätzungen.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| Title | Text | Nein | Notiztitel |
| BodyMarkdown | Markdown/Text | Ja | Inhalt |
| NoteType | Enum/Text | Ja | Kommentar, Zusammenfassung, Kritik, Gesprächsnotiz, Übungsnotiz, Frage, Idee |
| Visibility | Enum/Text | Ja | Privat, Intern, Bewerbungsfähig, Öffentlich |
| IsPinned | Boolean | Ja | angeheftet? |
| IsArchived | Boolean | Ja | archiviert? |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

Zuordnungstabellen:

- `course_notes`
- `module_notes`
- `project_notes`
- `application_notes`
- `skill_notes`

### 10.10 Tabelle `attachments`

Anhänge speichern Dateien nicht direkt in der Datenbank, sondern als Datei im lokalen Dateisystem. Die Tabelle enthält Metadaten.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| OriginalFileName | Text | Ja | ursprünglicher Dateiname |
| StoredFileName | Text | Ja | gespeicherter Dateiname |
| RelativePath | Text | Ja | relativer Pfad im Attachments-Ordner |
| MimeType | Text | Nein | MIME-Typ |
| FileSizeBytes | Integer | Nein | Dateigröße |
| Sha256Hash | Text | Nein | Prüfsumme |
| Description | Text | Nein | Beschreibung |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.11 Tabelle `evidences`

Nachweise verknüpfen Kurse, Skills, Bewerbungen oder Projekte mit Dateien und Angaben zum Nachweis.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| AttachmentId | Integer/FK | Nein | Datei/Screenshot/PDF |
| CourseId | Integer/FK | Nein | zugehöriger Kurs |
| SkillId | Integer/FK | Nein | nachgewiesener Skill |
| Title | Text | Ja | Nachweistitel |
| EvidenceType | Enum/Text | Ja | Zertifikat, Teilnahmebestätigung, Screenshot, Projektlink, Prüfungsnachweis, Sonstiges |
| Issuer | Text | Nein | Aussteller |
| IssueDate | Date | Nein | Ausstellungsdatum |
| ExpiryDate | Date | Nein | Ablaufdatum |
| CredentialUrl | Text | Nein | Zertifikatslink |
| CredentialId | Text | Nein | Zertifikatsnummer, falls vorhanden |
| Visibility | Enum/Text | Ja | Privat, Intern, Bewerbungsfähig, Öffentlich |
| Notes | Markdown/Text | Nein | Notizen |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.12 Tabelle `learning_tasks`

Lernaufgaben bilden konkrete To-dos, Wiedervorlagen und Planungen ab.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| Title | Text | Ja | Aufgabe |
| Description | Markdown/Text | Nein | Beschreibung |
| CourseId | Integer/FK | Nein | Kursbezug |
| ModuleId | Integer/FK | Nein | Modulbezug |
| ProjectId | Integer/FK | Nein | Projektbezug |
| JobApplicationId | Integer/FK | Nein | Bewerbungsbezug |
| Status | Enum/Text | Ja | Offen, Heute, In Arbeit, Wartet, Erledigt, Verworfen |
| Priority | Enum/Text | Ja | Niedrig, Normal, Hoch, Kritisch |
| DueDate | Date | Nein | Fälligkeit |
| ReminderDate | Date | Nein | Wiedervorlage |
| EstimatedMinutes | Integer | Nein | geplanter Aufwand |
| ActualMinutes | Integer | Nein | tatsächlicher Aufwand |
| CompletedAt | DateTime | Nein | Erledigt am |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.13 Tabelle `journal_entries`

Das Lernjournal dokumentiert Lernfortschritte, Erkenntnisse und Reflexion.

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| PublicId | Guid | Ja | stabile externe ID |
| EntryDate | Date | Ja | Datum |
| Title | Text | Nein | Titel |
| BodyMarkdown | Markdown/Text | Ja | Eintrag |
| CourseId | Integer/FK | Nein | Kursbezug |
| ProjectId | Integer/FK | Nein | Projektbezug |
| JobApplicationId | Integer/FK | Nein | Bewerbungsbezug |
| MinutesSpent | Integer | Nein | Lernzeit |
| MoodOrEnergy | Integer 1-5 | Nein | optionale subjektive Einschätzung |
| Visibility | Enum/Text | Ja | Privat, Intern, Bewerbungsfähig |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

### 10.14 Tags und Kategorien

Tags dienen zur freien Gruppierung.

Tabelle `tags`:

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| Name | Text | Ja | Tagname |
| ColorName | Text | Nein | optionale UI-Farbe als Name, nicht als Pflicht |
| Description | Text | Nein | Beschreibung |
| CreatedAt | DateTime | Ja | Erstellung |
| UpdatedAt | DateTime | Ja | Änderung |

Tabelle `tag_assignments`:

| Feld | Typ | Pflicht | Beschreibung |
|---|---:|---:|---|
| Id | Integer | Ja | interne ID |
| TagId | Integer/FK | Ja | Tag |
| EntityType | Text | Ja | Course, Skill, Project, Application, Link, Note, Evidence |
| EntityId | Integer | Ja | Zielobjekt-ID |
| CreatedAt | DateTime | Ja | Erstellung |

---

## 11. Status- und Wertelisten

### 11.1 Kursstatus

| Wert | Bedeutung |
|---|---|
| Planned | gefunden, aber noch nicht begonnen |
| InProgress | aktiv in Bearbeitung |
| Paused | begonnen, aktuell pausiert |
| Completed | abgeschlossen |
| Rejected | bewusst verworfen |
| Archived | nicht mehr aktiv relevant |

### 11.2 Priorität

| Wert | Bedeutung |
|---|---|
| Low | irgendwann interessant |
| Normal | normale Relevanz |
| High | wichtig für Projekt/Bewerbung |
| Critical | kurzfristig dringend |

### 11.3 Sichtbarkeit

| Wert | Bedeutung |
|---|---|
| Private | persönliche, nicht exportierbare Information |
| Internal | intern nutzbar |
| ApplicationReady | für Bewerbungen geeignet |
| Public | öffentlich unkritisch |

### 11.4 Linkstatus

| Wert | Bedeutung |
|---|---|
| New | neu erfasst |
| ToReview | prüfen |
| Read | gelesen/bearbeitet |
| Important | besonders wichtig |
| Outdated | veraltet |
| Broken | defekt |
| Archived | archiviert |

### 11.5 Nachweistypen

- Zertifikat,
- Teilnahmebestätigung,
- Abschluss-Screenshot,
- Projekt-Repository,
- Arbeitsprobe,
- Prüfungsnachweis,
- Kursabschlussseite,
- sonstiger Nachweis.

---

## 12. Funktionale Anforderungen

Die Anforderungen werden mit IDs versehen. Prioritäten:

- **MUSS**: für Version 1 zwingend notwendig.
- **SOLL**: für Version 1.x oder als sehr naheliegende Erweiterung vorgesehen.
- **KANN**: spätere optionale Erweiterung.

---

## 13. Modul: Kursverwaltung

### STC-F-001 Kurs anlegen — MUSS

Der Benutzer muss einen neuen Kurs erfassen können.

Pflichtfelder beim Anlegen:

- Titel,
- Kurstyp,
- Status,
- Priorität.

Optionale Felder:

- Anbieter,
- URL,
- Beschreibung,
- Sprache,
- Aufwand,
- Kosten,
- Start-/Enddatum,
- Nutzen-/Qualitätsbewertung,
- Sichtbarkeit.

Akzeptanzkriterien:

- Ein Kurs kann mit Minimaldaten gespeichert werden.
- Nach dem Speichern erscheint er in der Kursliste.
- Pflichtfelder werden validiert.
- Leere optionale Felder verhindern das Speichern nicht.

### STC-F-002 Kurs bearbeiten — MUSS

Alle Kursfelder müssen nachträglich bearbeitbar sein.

Akzeptanzkriterien:

- Änderungen werden gespeichert.
- `UpdatedAt` wird aktualisiert.
- Beziehungen zu Skills, Projekten und Bewerbungen bleiben erhalten.

### STC-F-003 Kurs archivieren statt löschen — MUSS

Kurse sollen standardmäßig archiviert und nicht hart gelöscht werden.

Akzeptanzkriterien:

- Archivierte Kurse erscheinen nicht in der Standardansicht.
- Sie können über einen Filter wieder angezeigt werden.
- Archivierung kann rückgängig gemacht werden.

### STC-F-004 Kurs hart löschen — SOLL

Ein endgültiges Löschen soll nur über eine bewusste Sonderaktion möglich sein.

Akzeptanzkriterien:

- Vor dem endgültigen Löschen erfolgt eine Sicherheitsabfrage.
- Das System weist auf abhängige Daten hin.
- Anhänge werden nicht versehentlich ohne Hinweis entfernt.

### STC-F-005 Kursstatus verwalten — MUSS

Der Status eines Kurses muss geändert werden können.

Akzeptanzkriterien:

- Statuswerte sind über eine definierte Liste auswählbar.
- Bei `Completed` kann ein Abschlussdatum gesetzt werden.
- Bei `InProgress` kann ein Startdatum gesetzt werden.

### STC-F-006 Kurs bewerten — MUSS

Der Benutzer muss Nutzen, Qualität und Relevanz bewerten können.

Akzeptanzkriterien:

- Bewertungen sind optional.
- Bewertungen werden in Listen und Detailansicht angezeigt.
- Sortierung nach Bewertung ist möglich.

### STC-F-007 Kurs als veraltet markieren — MUSS

Ein Kurs kann als fachlich veraltet markiert werden.

Akzeptanzkriterien:

- In Listen wird eine sichtbare Markierung angezeigt.
- Veraltete Kurse können gefiltert werden.
- Veraltete Kurse bleiben historisch erhalten.

### STC-F-008 Duplikaterkennung anhand URL — SOLL

Beim Erfassen einer URL soll das System auf mögliche Duplikate hinweisen.

Akzeptanzkriterien:

- URLs werden normalisiert.
- Bereits vorhandene gleiche oder sehr ähnliche URLs werden angezeigt.
- Der Benutzer kann trotzdem speichern, wenn es fachlich sinnvoll ist.

---

## 14. Modul: Anbieterverwaltung

### STC-F-020 Anbieter anlegen — MUSS

Anbieter wie O'Reilly, LinkedIn Learning, Udemy, GitHub oder Hersteller müssen verwaltet werden können.

Akzeptanzkriterien:

- Anbieter können angelegt, bearbeitet, archiviert werden.
- Kurse können einem Anbieter zugeordnet werden.
- Anbieter können ohne Kurs existieren.

### STC-F-021 Anbieter bewerten — SOLL

Anbieter können subjektiv bewertet werden.

Beispiele:

- gute technische Tiefe,
- oft zu oberflächlich,
- gute Zertifikate,
- für Bewerbungen anerkannt,
- zu teuer.

### STC-F-022 Keine Zugangsdaten speichern — MUSS

Das System darf keine Passwörter, API-Keys oder Zugangsdaten für Anbieter speichern.

Akzeptanzkriterien:

- Es gibt keine Passwortfelder für Anbieter.
- Dokumentation weist darauf hin, Zugangsdaten in einem Passwortmanager zu verwalten.

---

## 15. Modul: Skill- und Kompetenzverwaltung

### STC-F-030 Skills anlegen — MUSS

Der Benutzer muss Skills anlegen und kategorisieren können.

Beispiele:

- Linux Administration,
- Debian Packaging,
- C# WPF,
- SQL,
- PostgreSQL,
- IT-Security,
- DevOps,
- KI/LLM,
- technische Dokumentation.

### STC-F-031 Kurse mit Skills verknüpfen — MUSS

Ein Kurs muss mit einem oder mehreren Skills verknüpft werden können.

Akzeptanzkriterien:

- N:M-Beziehung zwischen Kursen und Skills.
- Skills werden in der Kursdetailansicht angezeigt.
- Kurse können nach Skill gefiltert werden.

### STC-F-032 Skill-Niveau erfassen — SOLL

Für Skills soll ein aktuelles Niveau, Zielniveau und Nachweisniveau erfasst werden.

Skala:

- 0 = nicht vorhanden,
- 1 = Grundlagen,
- 2 = einfache Praxis,
- 3 = beruflich nutzbar,
- 4 = fortgeschritten,
- 5 = expertennah.

### STC-F-033 Skill-Gap für Bewerbung anzeigen — MUSS

Für eine Bewerbung muss sichtbar sein, welche Skills gefordert sind und wie gut sie durch vorhandene Skills, Kurse und Nachweise abgedeckt sind.

Akzeptanzkriterien:

- Anforderungen einer Bewerbung können Skills zugeordnet werden.
- Das System zeigt Passung und Lücken an.
- Verknüpfte Kurse werden als mögliche Maßnahmen angezeigt.

---

## 16. Modul: Projektbezug

### STC-F-040 Projekte anlegen — MUSS

SASD-Projekte müssen angelegt und beschrieben werden können.

Beispiele:

- SASD-Training-Control,
- SASD Prompt Manager,
- LogSink,
- TaskHost,
- Linux-Client-Management,
- AurisDesk,
- Freelancer LaunchPad.

### STC-F-041 Kurse mit Projekten verknüpfen — MUSS

Ein Kurs kann einem oder mehreren Projekten zugeordnet werden.

Akzeptanzkriterien:

- In der Projektansicht werden relevante Kurse angezeigt.
- In der Kursansicht werden verknüpfte Projekte angezeigt.
- Projektbezogene Lernlisten können gefiltert werden.

### STC-F-042 GitHub-Repository-Link erfassen — SOLL

Projekte können mit GitHub-Repository-URLs verknüpft werden.

Akzeptanzkriterien:

- Repository-URL ist optional.
- Mehrere Links können über Ressourcenlinks ergänzt werden.
- Keine GitHub-API-Abhängigkeit in Version 1.

---

## 17. Modul: Bewerbungsbezug

### STC-F-050 Bewerbung oder Stelle erfassen — MUSS

Der Benutzer muss Bewerbungen, Stellenanzeigen und Projektanfragen erfassen können.

Pflichtfelder:

- Titel,
- Status.

Optionale Felder:

- Firma/Kunde,
- Link,
- Standort,
- Kontakt,
- Gehalt/Stundensatz,
- Notizen.

### STC-F-051 Anforderungen erfassen — MUSS

Zu einer Bewerbung müssen Anforderungen erfasst werden können.

Akzeptanzkriterien:

- Anforderungen können als Muss, Soll, Vorteil oder Unklar klassifiziert werden.
- Anforderungen können Skills zugeordnet werden.
- Eigene Passung kann bewertet werden.

### STC-F-052 Kurse mit Bewerbung verknüpfen — MUSS

Kurse können einer Bewerbung zugeordnet werden.

Beispiele:

- Kurs hilft direkt bei Anforderung X.
- Kurs eignet sich zur Gesprächsvorbereitung.
- Kurs liefert Nachweis für Skill Y.

### STC-F-053 Bewerbungsansicht — MUSS

Für jede Bewerbung gibt es eine eigene Übersicht.

Diese zeigt:

- Stammdaten,
- Anforderungen,
- Skill-Gaps,
- passende Kurse,
- abgeschlossene Kurse,
- offene Lernaufgaben,
- passende Nachweise,
- bewerbungsfähige Notizen.

### STC-F-054 Bewerbungsfähige Zusammenfassung erzeugen — SOLL

Das System soll aus einer Bewerbung eine Markdown-Zusammenfassung erzeugen.

Inhalt:

- relevante Skills,
- passende abgeschlossene Kurse,
- noch offene Lernpunkte,
- Nachweise,
- mögliche Formulierungen für Anschreiben oder Gesprächsvorbereitung.

Private Notizen dürfen nicht enthalten sein.

---

## 18. Modul: Kursinhalte, Module und Kapitel

### STC-F-060 Kursstruktur erfassen — MUSS

Ein Kurs muss in Module, Kapitel, Lektionen oder Abschnitte gegliedert werden können.

Akzeptanzkriterien:

- Kursmodule können angelegt, bearbeitet, sortiert und gelöscht/archiviert werden.
- Eine einfache Hierarchie ist möglich.
- Fortschritt pro Modul kann gepflegt werden.

### STC-F-061 Fortschritt pro Modul — MUSS

Jedes Modul hat einen Bearbeitungsstatus.

Statuswerte:

- Offen,
- In Arbeit,
- Erledigt,
- Übersprungen.

### STC-F-062 Kursfortschritt berechnen — SOLL

Aus den Modulstatuswerten soll ein Kursfortschritt berechnet werden.

Beispiel:

- 10 Module,
- 4 erledigt,
- 1 übersprungen,
- Fortschritt abhängig von gewählter Berechnungslogik.

Für Version 1 genügt eine einfache Prozentanzeige auf Basis erledigter Module.

### STC-F-063 Zusammenfassung und offene Fragen pro Modul — MUSS

Zu jedem Modul können Zusammenfassung, offene Fragen und Übungsnotizen erfasst werden.

---

## 19. Modul: Link- und Ressourcenverwaltung

### STC-F-070 Link erfassen — MUSS

Der Benutzer muss Links erfassen können.

Pflichtfeld:

- URL.

Optionale Felder:

- Titel,
- Beschreibung,
- Linktyp,
- Status,
- Wichtigkeit,
- Kommentar,
- Sichtbarkeit.

### STC-F-071 Links mehreren Objekten zuordnen — MUSS

Ein Link kann mit mehreren Objekten verknüpft werden.

Beispiele:

- ein GitHub-Repo passt zu Kurs und Projekt,
- eine Herstellerdoku passt zu Skill und Bewerbung,
- eine Stellenanzeige passt zu Bewerbung und Lernaufgabe.

### STC-F-072 Linkstatus verwalten — MUSS

Links müssen einen Bearbeitungsstatus haben.

Statuswerte:

- Neu,
- Prüfen,
- Gelesen,
- Wichtig,
- Veraltet,
- Defekt,
- Archiviert.

### STC-F-073 Linkprüfung — SOLL

Das System soll Links manuell prüfen können.

Akzeptanzkriterien:

- Prüfung wird bewusst durch Benutzer gestartet.
- HTTP-Status und Prüfzeitpunkt werden gespeichert.
- Fehler führen nicht zum Programmabbruch.
- Keine aggressive automatische Massenprüfung.

### STC-F-074 Webarchivierung — KANN

Später kann eine lokale oder externe Archivierung ergänzt werden.

Nicht Bestandteil von Version 1:

- Screenshots von Webseiten,
- PDF-Kopien von Webseiten,
- automatische Inhaltsanalyse.

---

## 20. Modul: Notizen und Wissensbasis

### STC-F-080 Notizen erfassen — MUSS

Zu Kursen, Modulen, Skills, Projekten und Bewerbungen können Notizen erfasst werden.

### STC-F-081 Markdown-Unterstützung — MUSS

Notizen werden als Markdown gespeichert.

Mindestunterstützung:

- Überschriften,
- Listen,
- Codeblöcke,
- Links,
- einfache Tabellen als Text.

### STC-F-082 Notizsichtbarkeit — MUSS

Jede Notiz hat eine Sichtbarkeit.

Private Notizen dürfen nicht in bewerbungsfähigen Exporten erscheinen.

### STC-F-083 Lange Kursnotizen — SOLL

Für längere Kursmitschriften muss die Detailansicht ausreichend Platz bieten.

Umsetzung Version 1:

- großes Textfeld mit Markdown,
- später optional Vorschau.

### STC-F-084 Versionierung von Notizen — KANN

Eine echte Versionierung ist nicht Bestandteil von Version 1.

Für Version 1 genügt:

- CreatedAt,
- UpdatedAt,
- optional Audit-Log für wichtige Änderungen.

---

## 21. Modul: Nachweise, Zertifikate und Dateien

### STC-F-090 Nachweise erfassen — MUSS

Nachweise müssen erfasst werden können.

Beispiele:

- Zertifikats-PDF,
- Screenshot eines Kursabschlusses,
- Teilnahmebestätigung,
- GitHub-Repository als Arbeitsprobe,
- Link zu Credential-Seite.

### STC-F-091 Datei anhängen — MUSS

Dateien können lokal in den Attachments-Ordner kopiert und mit Metadaten gespeichert werden.

Akzeptanzkriterien:

- Datei wird nicht in die Datenbank geschrieben.
- Datei erhält einen stabilen internen Ablagepfad.
- Originaldateiname bleibt erhalten.
- Prüfsumme kann gespeichert werden.

### STC-F-092 Nachweise mit Kursen und Skills verknüpfen — MUSS

Ein Nachweis kann einem Kurs und optional einem Skill zugeordnet werden.

### STC-F-093 Ablaufdatum und Wiedervorlage — SOLL

Nachweise können ein Ablaufdatum haben.

Akzeptanzkriterien:

- Abgelaufene oder bald ablaufende Nachweise werden im Dashboard angezeigt.
- Eine Lernaufgabe zur Erneuerung kann angelegt werden.

### STC-F-094 Bewerbungsfähige Nachweise filtern — MUSS

Nachweise mit Sichtbarkeit `ApplicationReady` oder `Public` können für Bewerbungen gefiltert werden.

Private Nachweise werden nicht exportiert.

---

## 22. Modul: Lernaufgaben, Planung und Wiedervorlagen

### STC-F-100 Lernaufgabe anlegen — MUSS

Der Benutzer kann Lernaufgaben anlegen.

Beispiele:

- Kapitel 3 durcharbeiten,
- Kurs für Bewerbung bis Freitag prüfen,
- Zertifikat herunterladen,
- Notizen zusammenfassen,
- GitHub-Beispiel nachbauen.

### STC-F-101 Fälligkeit und Wiedervorlage — MUSS

Eine Aufgabe kann Fälligkeit und Wiedervorlage besitzen.

### STC-F-102 Aufgabenstatus — MUSS

Statuswerte:

- Offen,
- Heute,
- In Arbeit,
- Wartet,
- Erledigt,
- Verworfen.

### STC-F-103 Kanban-Ansicht — SOLL

Eine einfache Kanban-Ansicht nach Aufgabenstatus ist für Version 1.x vorgesehen.

Version 1 darf zunächst eine Tabellenansicht verwenden.

### STC-F-104 Kalenderansicht — KANN

Eine Kalenderansicht ist spätere Erweiterung.

---

## 23. Modul: Lernjournal

### STC-F-110 Journal-Eintrag erfassen — MUSS

Der Benutzer kann Lernjournal-Einträge erfassen.

Ein Journal-Eintrag enthält:

- Datum,
- Text,
- optionale Lernzeit,
- optionale Zuordnung zu Kurs, Projekt oder Bewerbung.

### STC-F-111 Journal nach Zeitraum filtern — MUSS

Journal-Einträge können nach Zeitraum gefiltert werden.

### STC-F-112 Wochen-/Monatsrückblick — SOLL

Das System soll später aus Journaldaten eine einfache Zusammenfassung erstellen.

---

## 24. Modul: Suche, Filter, Ansichten und Dashboard

### STC-F-120 Volltextsuche — MUSS

Die Anwendung muss über zentrale Textfelder suchen können.

Mindestumfang:

- Kurstitel,
- Kursbeschreibung,
- Anbieter,
- Skills,
- Projektnamen,
- Bewerbungen,
- Linktitel,
- Notizinhalte.

Für Version 1 genügt eine einfache SQLite-gestützte Suche. SQLite FTS kann später ergänzt werden.

### STC-F-121 Filter — MUSS

Listen müssen filterbar sein nach:

- Status,
- Priorität,
- Anbieter,
- Skill,
- Projekt,
- Bewerbung,
- Sichtbarkeit,
- Archivstatus,
- Veraltet-Status,
- Nachweis vorhanden/nicht vorhanden.

### STC-F-122 Sortierung — MUSS

Listen müssen sortierbar sein nach:

- Titel,
- Anbieter,
- Status,
- Priorität,
- Startdatum,
- Abschlussdatum,
- Bewertung,
- Änderungsdatum.

### STC-F-123 Gespeicherte Ansichten — SOLL

Häufige Filterkombinationen sollen gespeichert werden können.

Beispiele:

- aktive Kurse für Linux Engineer,
- bewerbungsfähige Nachweise,
- Kurse mit hoher Priorität,
- pausierte Kurse,
- veraltete Links.

### STC-F-124 Dashboard — MUSS

Die Startseite zeigt eine kompakte Übersicht.

Pflichtbestandteile:

- aktive Kurse,
- hoch priorisierte Kurse,
- offene Lernaufgaben,
- bald fällige Aufgaben,
- Bewerbungen mit offenen Skill-Gaps,
- abgeschlossene Kurse der letzten Zeit,
- Nachweise ohne Datei oder mit Ablaufdatum.

---

## 25. Modul: Import, Export und Berichte

### STC-F-130 CSV-Import — MUSS

Kurse müssen aus CSV importiert werden können.

Mindestfelder:

- Titel,
- Anbieter,
- URL,
- Status,
- Priorität,
- Tags/Skills optional.

Akzeptanzkriterien:

- Import zeigt Vorschau.
- Fehlerhafte Zeilen werden gemeldet.
- Dubletten werden nach URL/Titel erkannt.

### STC-F-131 CSV-Export — MUSS

Listen können als CSV exportiert werden.

Mindestumfang:

- Kurse,
- Anbieter,
- Skills,
- Projekte,
- Bewerbungen,
- Nachweise,
- Links.

### STC-F-132 Markdown-Export Kurs — MUSS

Ein einzelner Kurs kann als Markdown exportiert werden.

Inhalt:

- Stammdaten,
- Anbieter,
- Status,
- Skills,
- Projekte,
- Bewerbungen,
- Module,
- Links,
- Notizen abhängig von Sichtbarkeit,
- Nachweise.

### STC-F-133 Markdown-Export Bewerbung — MUSS

Eine Bewerbung kann als Markdown-Bericht exportiert werden.

Private Inhalte sind auszuschließen.

### STC-F-134 Markdown-Export Projekt — SOLL

Ein Projekt kann als Markdown-Bericht exportiert werden.

### STC-F-135 PDF-Export — KANN

PDF-Export ist nicht verpflichtend für Version 1.

Vorgehen:

- zuerst Markdown sauber erzeugen,
- später PDF aus Markdown generieren.

### STC-F-136 Vollständiger Backup-Export — MUSS

Das System muss einen vollständigen Backup-Export erstellen können.

Inhalt:

- SQLite-Datenbank,
- Attachments,
- Einstellungen,
- Export-Metadaten.

Format:

- ZIP-Datei.

---

## 26. Modul: Backup und Wiederherstellung

### STC-F-140 Manuelles Backup — MUSS

Der Benutzer kann ein Backup manuell erzeugen.

Akzeptanzkriterien:

- Backup wird als ZIP-Datei erzeugt.
- Dateiname enthält Datum und Uhrzeit.
- Backup enthält Datenbank und Anhänge.

### STC-F-141 Backup vor Migration — SOLL

Vor Datenbankmigrationen soll ein automatisches Backup angeboten werden.

### STC-F-142 Wiederherstellung — SOLL

Eine Wiederherstellung aus Backup ist für Version 1.x vorgesehen.

Für Version 1 genügt dokumentiertes manuelles Restore:

- Anwendung schließen,
- Datenordner sichern,
- Backup entpacken,
- Datenbank und Attachments ersetzen.

### STC-F-143 Backup-Prüfung — SOLL

Das System soll prüfen können, ob ein Backup vollständig ist.

---

## 27. Modul: Datenschutz, Sicherheit und Exportkontrolle

### STC-F-150 Lokale Datenhaltung — MUSS

Daten werden standardmäßig lokal gespeichert.

### STC-F-151 Keine Secrets speichern — MUSS

Das System speichert keine Passwörter, API-Keys oder Zugangsdaten.

### STC-F-152 Sichtbarkeit bei Export beachten — MUSS

Exporte müssen die Sichtbarkeit respektieren.

Regel:

- `Private` wird nur bei internem Voll-Export berücksichtigt.
- `Internal` kann in internen Berichten enthalten sein.
- `ApplicationReady` und `Public` dürfen in Bewerbungsberichten erscheinen.

### STC-F-153 Private Notizen kennzeichnen — MUSS

Private Notizen müssen in der UI klar erkennbar sein.

### STC-F-154 Änderungsprotokoll — SOLL

Wichtige Operationen können im Audit-Log protokolliert werden.

Beispiele:

- Kurs gelöscht/archiviert,
- Nachweis gelöscht,
- Backup erzeugt,
- Export erzeugt.

### STC-F-155 Verschlüsselung sensibler Notizen — KANN

Eine Verschlüsselung einzelner Notizen ist spätere Erweiterung.

Nicht Bestandteil von Version 1.

---

## 28. Benutzeroberfläche

### 28.1 Grundlayout

Die Anwendung erhält ein klassisches Desktop-Layout:

```text
+-------------------------------------------------------------+
| Menü / Toolbar / Suche                                      |
+----------------------+--------------------------------------+
| Navigation           | Hauptbereich                         |
| - Dashboard          | Listen, Details, Formulare           |
| - Kurse              |                                      |
| - Anbieter           |                                      |
| - Skills             |                                      |
| - Projekte           |                                      |
| - Bewerbungen        |                                      |
| - Links              |                                      |
| - Nachweise          |                                      |
| - Aufgaben           |                                      |
| - Journal            |                                      |
| - Exporte            |                                      |
+----------------------+--------------------------------------+
```

### 28.2 Navigation

Pflicht-Navigationspunkte:

- Dashboard,
- Kurse,
- Anbieter,
- Skills,
- Projekte,
- Bewerbungen,
- Links/Ressourcen,
- Nachweise,
- Lernaufgaben,
- Lernjournal,
- Import/Export,
- Einstellungen.

### 28.3 Kursliste

Die Kursliste zeigt mindestens:

- Titel,
- Anbieter,
- Status,
- Priorität,
- Skills,
- Projektbezug,
- Bewerbungsbezug,
- Start-/Abschlussdatum,
- Bewertung,
- veraltet/archiviert.

Funktionen:

- Suche,
- Filter,
- Sortierung,
- neuer Kurs,
- bearbeiten,
- archivieren,
- Export.

### 28.4 Kursdetailansicht

Die Kursdetailansicht wird in Tabs gegliedert.

Pflicht-Tabs:

1. Übersicht,
2. Inhalte/Module,
3. Skills,
4. Projekte/Bewerbungen,
5. Links,
6. Notizen,
7. Nachweise,
8. Aufgaben/Journal.

### 28.5 Bewerbungsdetailansicht

Die Bewerbungsdetailansicht zeigt:

- Stelle/Projekt,
- Anforderungen,
- Skill-Gap,
- passende Kurse,
- Nachweise,
- Lernaufgaben,
- bewerbungsfähige Zusammenfassung.

### 28.6 Schnellerfassung

Eine einfache Schnellerfassung soll mindestens Links und Kurse schnell anlegen können.

Version 1:

- Dialog „Neuer Link“ mit URL, Titel, Typ, Kommentar, Zuordnung.
- Dialog „Neuer Kurs“ mit Minimalfeldern.

Später:

- Browser-Bookmarklet,
- Zwischenablage-Erkennung,
- Import aus Browser-Bookmarks.

### 28.7 Markdown-Eingabe

Notizen und Zusammenfassungen werden als Markdown erfasst.

Version 1:

- plain Textfeld,
- Monospace optional,
- Markdown wird gespeichert.

Version 1.x:

- Vorschau,
- einfache Toolbar.

---

## 29. Wichtige Workflows

### 29.1 Workflow: Neuen O'Reilly-Kurs erfassen

1. Benutzer öffnet „Kurse“.
2. Benutzer klickt „Neu“.
3. Benutzer erfasst Titel, Anbieter O'Reilly, URL, Status `Planned`, Priorität.
4. Benutzer verknüpft Skills, z.B. Linux, Performance, Security.
5. Benutzer verknüpft Projekt oder Bewerbung.
6. Benutzer speichert.
7. Kurs erscheint in Kursliste und Dashboard, wenn relevant.

Akzeptanzkriterium:

- Der Kurs ist nach Skill, Anbieter und Status auffindbar.

### 29.2 Workflow: Kurs für Bewerbung prüfen

1. Benutzer öffnet Bewerbung.
2. Benutzer erfasst Anforderungen.
3. Anforderungen werden Skills zugeordnet.
4. Benutzer verknüpft passende Kurse.
5. Skill-Gap-Ansicht zeigt Lücken.
6. Benutzer legt Lernaufgaben zur Vorbereitung an.
7. Benutzer exportiert bewerbungsfähige Zusammenfassung.

Akzeptanzkriterium:

- Private Notizen erscheinen nicht im Export.

### 29.3 Workflow: Kurs abschließen

1. Benutzer öffnet Kurs.
2. Benutzer markiert Module als erledigt.
3. Benutzer ergänzt Abschlussnotiz.
4. Benutzer setzt Kursstatus auf `Completed`.
5. Benutzer fügt Zertifikat oder Screenshot als Nachweis hinzu.
6. Kurs erscheint als abgeschlossener Kurs.

Akzeptanzkriterium:

- Abschlussdatum und Nachweis sind sichtbar.

### 29.4 Workflow: Weiterführenden Link auswerten

1. Benutzer legt Link an.
2. Link wird Kurs, Skill oder Projekt zugeordnet.
3. Benutzer kommentiert Nutzen.
4. Linkstatus wird von `New` auf `Read` oder `Important` gesetzt.
5. Link ist in der Ressourcenliste und im Kurs sichtbar.

### 29.5 Workflow: Backup erzeugen

1. Benutzer öffnet Import/Export oder Einstellungen.
2. Benutzer klickt „Backup erstellen“.
3. System erstellt ZIP mit Datenbank und Anhängen.
4. System zeigt Speicherort an.
5. Audit-Log erhält Eintrag.

---

## 30. Entscheidungslogik und Berechnungen

### 30.1 Kursfortschritt

Version 1 berechnet Fortschritt einfach:

```text
Fortschritt = erledigte Module / alle nicht archivierten Module * 100
```

Sonderregeln:

- Hat ein Kurs keine Module, wird kein Fortschritt berechnet.
- Übersprungene Module werden zunächst wie nicht erledigt behandelt.
- Eine spätere Einstellung kann übersprungene Module aus der Berechnung herausnehmen.

### 30.2 Aufwand-Nutzen-Score

Für Version 1 kann ein einfacher Score berechnet werden:

```text
Score = Nutzenbewertung + Relevanzbewertung + Qualitätsbewertung - Aufwandsfaktor
```

Der Score ist nur eine Entscheidungshilfe und darf nicht als objektive Wahrheit dargestellt werden.

### 30.3 Skill-Gap

Für Bewerbungen wird pro Anforderung geprüft:

- Gibt es einen zugeordneten Skill?
- Welches aktuelle Skill-Level ist erfasst?
- Welches Ziel- oder Anforderungslevel ist notwendig?
- Gibt es passende Kurse?
- Gibt es Nachweise?

Anzeige:

| Zustand | Bedeutung |
|---|---|
| Grün | gut abgedeckt |
| Gelb | teilweise abgedeckt |
| Rot | Lücke |
| Grau | unklar / nicht bewertet |

Farben sind UI-Hinweise. Die textliche Bewertung muss ebenfalls sichtbar sein, damit die Ansicht auch ohne Farberkennung verständlich bleibt.

### 30.4 Duplikaterkennung bei Links

Normalisierung:

- führende/trailing Leerzeichen entfernen,
- Schema und Host lowercase,
- abschließenden Slash vereinheitlichen,
- typische Tracking-Parameter optional entfernen.

Bei gleicher normalisierter URL wird ein Hinweis angezeigt.

---

## 31. Import- und Exportformate

### 31.1 CSV-Import Kurse

Beispielspalten:

```csv
title,provider,url,status,priority,skills,tags,description
"Linux Performance Tools","O'Reilly","https://...","Planned","High","Linux;Performance","job;linux","..."
```

Importregeln:

- unbekannte Anbieter können optional automatisch angelegt werden,
- unbekannte Skills können optional automatisch angelegt werden,
- Status und Priorität werden validiert,
- URL-Duplikate werden angezeigt.

### 31.2 CSV-Export

CSV-Exporte verwenden UTF-8.

Trennzeichen:

- Standard: Semikolon für deutsche Excel-Kompatibilität,
- optional Komma.

### 31.3 Markdown-Export Kurs

Struktur:

```markdown
# Kurs: <Titel>

## Überblick
- Anbieter:
- Status:
- Priorität:
- URL:
- Skills:
- Projekte:
- Bewerbungen:

## Zusammenfassung
...

## Module
...

## Links
...

## Notizen
...

## Nachweise
...
```

### 31.4 Markdown-Export Bewerbung

Struktur:

```markdown
# Bewerbungsübersicht: <Titel>

## Stelle / Projekt
...

## Anforderungen und Skill-Gap
...

## Relevante Kurse
...

## Nachweise
...

## Gesprächsvorbereitung
...
```

### 31.5 Backup-ZIP

Backup-Struktur:

```text
sasd-training-control-backup-2026-07-03-120000.zip
├── metadata.json
├── data/
│   └── sasd-training-control.db
├── attachments/
└── settings/
    └── settings.json
```

`metadata.json` enthält:

- App-Version,
- Datenbankschema-Version,
- Erstellungsdatum,
- Anzahl Kurse,
- Anzahl Anhänge,
- optionale Prüfsummen.

---

## 32. Fehlerbehandlung

### 32.1 Grundsätze

Fehler müssen verständlich angezeigt werden. Technische Details können in Logs erscheinen, aber nicht als kryptische Meldung im Vordergrund.

### 32.2 Typische Fehlerfälle

| Fehlerfall | Verhalten |
|---|---|
| Datenbank nicht erreichbar | verständliche Fehlermeldung, Pfad anzeigen |
| Anhang fehlt | Hinweis anzeigen, Objekt bleibt erhalten |
| CSV fehlerhaft | Zeilennummer und Fehler anzeigen |
| Exportpfad nicht beschreibbar | Benutzer neuen Pfad wählen lassen |
| Linkprüfung schlägt fehl | Link als nicht prüfbar markieren, kein Absturz |
| Migration schlägt fehl | Backup-Hinweis, Fehlerlog, Anwendung nicht blind fortsetzen |

### 32.3 Logging

Version 1 soll eine einfache lokale Logdatei schreiben.

Log-Inhalte:

- Start/Stop der Anwendung,
- Datenbankmigrationen,
- Backup/Export,
- unerwartete Fehler.

Nicht loggen:

- private Notizinhalte,
- vollständige Bewerbungsnotizen,
- Dateiinhalte,
- Zugangsdaten.

---

## 33. Tests

### 33.1 Teststrategie

Das Projekt wird testbar aufgebaut. Es soll nicht nur „zusammengeklickt“ werden.

Testarten:

- Domain-Tests,
- Application-Service-Tests,
- Repository-/SQLite-Tests,
- Import-/Export-Tests,
- manuelle UI-Testfälle.

### 33.2 Muss-Testfälle Version 1

| Test-ID | Beschreibung |
|---|---|
| STC-T-001 | Kurs mit Minimaldaten anlegen |
| STC-T-002 | Kurs bearbeiten und UpdatedAt prüfen |
| STC-T-003 | Kurs archivieren und wiederherstellen |
| STC-T-004 | Anbieter anlegen und Kurs zuordnen |
| STC-T-005 | Skill anlegen und Kurs verknüpfen |
| STC-T-006 | Projekt anlegen und Kurs verknüpfen |
| STC-T-007 | Bewerbung anlegen und Anforderungen erfassen |
| STC-T-008 | Skill-Gap für Bewerbung berechnen |
| STC-T-009 | Link anlegen und Kurs zuordnen |
| STC-T-010 | URL-Duplikat erkennen |
| STC-T-011 | Notiz mit Sichtbarkeit privat speichern |
| STC-T-012 | Bewerbungs-Export ohne private Notizen erzeugen |
| STC-T-013 | Nachweis mit Datei speichern |
| STC-T-014 | Backup-ZIP erzeugen |
| STC-T-015 | CSV-Kursimport mit gültigen Daten |
| STC-T-016 | CSV-Kursimport mit fehlerhafter Zeile |
| STC-T-017 | Markdown-Kursexport erzeugen |
| STC-T-018 | Suchfilter nach Status und Skill anwenden |

### 33.3 Manuelle UI-Abnahmetests

Mindestens diese Wege müssen manuell getestet werden:

1. Anwendung frisch starten.
2. Demo-Datenbank erzeugen.
3. Kurs anlegen.
4. Kurs mit Skill, Projekt und Bewerbung verknüpfen.
5. Link und Notiz hinzufügen.
6. Nachweis anhängen.
7. Bewerbungsansicht öffnen.
8. Export erzeugen.
9. Backup erzeugen.
10. Anwendung schließen und erneut öffnen.

---

## 34. Dokumentation

### 34.1 Repository-Dokumentation

Pflichtdokumente:

- `README.md`,
- `CHANGELOG.md`,
- `docs/architecture/architecture.md`,
- `docs/database/data-model.md`,
- `docs/user-guide/user-guide.md`,
- `docs/test/test-plan.md`,
- `docs/security/security-baseline.md`,
- `docs/import-export/import-export.md`.

### 34.2 README-Inhalt

README soll enthalten:

- Zweck des Projekts,
- Status,
- Screenshots später,
- Build-Anleitung,
- Startanleitung,
- Datenordner,
- Backup-Hinweis,
- Abgrenzung zu LMS-Systemen.

### 34.3 Entwicklerdokumentation

Die Entwicklerdokumentation beschreibt:

- Projektstruktur,
- Schichtenmodell,
- Datenmodell,
- Migrationsstrategie,
- Teststrategie,
- Coding-Standards,
- Release-Prozess.

### 34.4 Benutzerdokumentation

Die Benutzerdokumentation beschreibt:

- Kurs anlegen,
- Anbieter verwalten,
- Skills verwenden,
- Bewerbungen auswerten,
- Links verwalten,
- Notizen schreiben,
- Nachweise anhängen,
- Exporte erzeugen,
- Backup erstellen.

---

## 35. Sicherheits- und Datenschutzkonzept

### 35.1 Datenklassifizierung

Daten werden fachlich klassifiziert:

| Klasse | Beispiele | Schutzbedarf |
|---|---|---|
| Öffentlich | öffentliche Kurslinks, GitHub-Repos | niedrig |
| Intern | SASD-Projektbezüge, Skilllisten | mittel |
| Privat | persönliche Kommentare, Bewerbungsnotizen | hoch |
| Nachweise | Zertifikate, Screenshots | mittel bis hoch |

### 35.2 Exportrisiken

Besonderes Risiko:

- private Kommentare versehentlich in Bewerbungsunterlagen exportieren.

Gegenmaßnahme:

- Sichtbarkeitspflicht bei Notizen und Nachweisen,
- Exportfilter,
- Vorschau vor Export,
- deutliche Kennzeichnung privater Inhalte.

### 35.3 Dateirisiken

Anhänge können persönliche Daten enthalten.

Gegenmaßnahmen:

- lokale Ablage,
- keine automatische Cloud-Synchronisation durch das Programm,
- Exporthinweis,
- Backup-Hinweis.

### 35.4 Keine Geheimnisse

Das System speichert keine:

- Passwörter,
- Tokens,
- API-Keys,
- Zugangsdaten für Lernplattformen.

---

## 36. Performance-Anforderungen

Version 1 soll für folgende Größen stabil funktionieren:

| Objekt | Zielgröße Version 1 |
|---|---:|
| Kurse | 1.000 |
| Anbieter | 100 |
| Skills | 500 |
| Projekte | 200 |
| Bewerbungen | 500 |
| Links | 10.000 |
| Notizen | 10.000 |
| Anhänge | 5.000 |
| Journal-Einträge | 5.000 |

Antwortzeiten auf einem normalen Windows-PC:

| Aktion | Ziel |
|---|---:|
| Anwendung starten | unter 5 Sekunden bei normaler Datenmenge |
| Kursliste laden | unter 2 Sekunden |
| Suche/Filter anwenden | unter 2 Sekunden |
| Kursdetail öffnen | unter 1 Sekunde |
| Markdown-Export einzelner Kurs | unter 5 Sekunden |
| Backup | abhängig von Anhanggröße, Fortschritt anzeigen |

---

## 37. Barrierearmut und Bedienbarkeit

Version 1 soll einfache Bedienbarkeit berücksichtigen:

- klare Beschriftungen,
- keine ausschließlich farbabhängige Information,
- Tastaturbedienbarkeit für Hauptaktionen,
- ausreichend große Eingabefelder,
- Tabellen mit lesbaren Spalten,
- Suchfeld gut erreichbar,
- Bestätigungsdialoge bei riskanten Aktionen.

---

## 38. Versions- und Releaseplanung

### 38.1 Version 0.1 — Fundament

Ziel: startfähige Anwendung mit Datenbank und Kursverwaltung.

Umfang:

- Repository-Struktur,
- WPF-Grundgerüst,
- SQLite-Datenbank,
- Migrationen,
- Anbieter,
- Kurse,
- Skills,
- einfache Kurs-Skill-Zuordnung,
- Kursliste,
- Kursdetail,
- einfache Suche,
- Tests für Domain und Persistenz.

### 38.2 Version 0.2 — Beziehungen und Bewerbungen

Umfang:

- Projekte,
- Bewerbungen,
- Anforderungen,
- Kurs-Projekt-Zuordnung,
- Kurs-Bewerbung-Zuordnung,
- Skill-Gap-Grundansicht,
- Markdown-Export Bewerbung.

### 38.3 Version 0.3 — Inhalte, Links, Notizen

Umfang:

- Kursmodule,
- Fortschritt,
- Ressourcenlinks,
- Notizen mit Markdown,
- Sichtbarkeit,
- Linkduplikaterkennung,
- Markdown-Kursexport.

### 38.4 Version 0.4 — Nachweise, Anhänge, Backup

Umfang:

- Anhänge,
- Nachweise,
- Zertifikatsdaten,
- Backup-ZIP,
- Exportkontrolle,
- Audit-Log-Grundlagen.

### 38.5 Version 0.5 — Aufgaben, Journal, Dashboard

Umfang:

- Lernaufgaben,
- Wiedervorlagen,
- Lernjournal,
- Dashboard,
- gespeicherte Ansichten.

### 38.6 Version 1.0 — Erste produktive Version

Version 1.0 ist erreicht, wenn:

- alle Muss-Funktionen stabil nutzbar sind,
- Datenbankmigrationen funktionieren,
- Backup erzeugt werden kann,
- Export private Inhalte respektiert,
- Kernworkflows dokumentiert und getestet sind,
- README und Benutzerhandbuch vorhanden sind.

---

## 39. MVP-Abgrenzung

### 39.1 Muss für erste arbeitsfähige Version

Für eine erste arbeitsfähige Version müssen vorhanden sein:

- Kurse,
- Anbieter,
- Skills,
- Projekte,
- Bewerbungen,
- Anforderungen,
- Kurs-Skill-Verknüpfung,
- Kurs-Projekt-Verknüpfung,
- Kurs-Bewerbungs-Verknüpfung,
- Links,
- Notizen,
- Nachweise,
- Aufgaben,
- Journal,
- Suche,
- Filter,
- Markdown-Export,
- CSV-Import/Export,
- Backup.

### 39.2 Darf später kommen

Später:

- PDF-Export,
- Browser-Erweiterung,
- Kalenderintegration,
- echte Rollen/Rechte,
- Verschlüsselung einzelner Notizen,
- KI-Zusammenfassung,
- Webversion,
- Synchronisation,
- automatische Webseitenarchivierung,
- GitHub-API-Integration,
- Kanban-Board,
- Gantt-/Timeline-Ansicht.

---

## 40. Akzeptanzkriterien Version 1.0

Version 1.0 gilt als fachlich akzeptiert, wenn folgende Kriterien erfüllt sind:

1. Ein neuer Kurs kann mit Anbieter, URL, Status, Priorität und Beschreibung erfasst werden.
2. Ein Kurs kann mit mehreren Skills verknüpft werden.
3. Ein Kurs kann mit mehreren Projekten verknüpft werden.
4. Ein Kurs kann mit mehreren Bewerbungen verknüpft werden.
5. Eine Bewerbung kann Anforderungen enthalten.
6. Anforderungen können Skills zugeordnet werden.
7. Für eine Bewerbung ist ein einfacher Skill-Gap sichtbar.
8. Kursmodule können erfasst und als erledigt markiert werden.
9. Links können Kursen, Projekten, Bewerbungen oder Skills zugeordnet werden.
10. Notizen können als Markdown gespeichert werden.
11. Private Notizen werden nicht in Bewerbungsberichte exportiert.
12. Nachweise können mit Dateien verknüpft werden.
13. Anhänge werden lokal und nachvollziehbar abgelegt.
14. Lernaufgaben können mit Fälligkeit gepflegt werden.
15. Journal-Einträge können erfasst werden.
16. Die Kursliste ist durchsuch- und filterbar.
17. Das Dashboard zeigt aktive Kurse und offene Aufgaben.
18. Kurse können als Markdown exportiert werden.
19. Bewerbungen können als Markdown exportiert werden.
20. Kursdaten können als CSV exportiert werden.
21. Ein CSV-Import für Kurse funktioniert.
22. Ein vollständiges Backup kann erzeugt werden.
23. Anwendung startet nach Neustart mit denselben Daten.
24. Archivierte Kurse verschwinden aus Standardlisten und können wieder eingeblendet werden.
25. README, Architektur-, Datenbank-, Benutzer- und Testdokumentation sind vorhanden.

---

## 41. Risiken und Gegenmaßnahmen

| Risiko | Auswirkung | Gegenmaßnahme |
|---|---|---|
| Funktionsumfang wird zu groß | Projekt bleibt unfertig | klare Versionierung 0.1 bis 1.0 |
| Zu komplexes Datenmodell | Entwicklung stockt | einfache Kernrelationen zuerst |
| UI wird überladen | Nutzung wird mühsam | Listen + Detailtabs statt Megaformular |
| Private Notizen landen im Export | Bewerbungsrisiko | Sichtbarkeit, Exportfilter, Vorschau |
| Anhänge gehen verloren | Nachweise fehlen | zentraler Attachments-Ordner + Backup |
| Backup wird vergessen | Datenverlust | Backup-Funktion prominent platzieren |
| Import erzeugt Dubletten | Datenqualität sinkt | URL-/Titel-Dublettenprüfung |
| Anwendung wird zum Bookmark-Friedhof | Ziel verfehlt | Pflicht zur fachlichen Zuordnung fördern |
| Perfektionismus bremst Umsetzung | kein MVP | bewusst kleine Releases |

---

## 42. Offene technische Entscheidungen

Diese Punkte müssen spätestens vor Umsetzung der jeweiligen Funktion entschieden werden:

1. WPF mit strengem MVVM oder pragmatischem MVVM-light?
2. Entity Framework Core oder eigener Repository-Layer mit Dapper/SQLite?
3. Soll Markdown-Vorschau direkt in Version 1 enthalten sein?
4. Wird PDF-Export über externes Tool oder eigene Bibliothek umgesetzt?
5. Sollen Anhänge immer kopiert oder auch nur verlinkt werden können?
6. Sollen CSV-Importe unbekannte Skills automatisch anlegen dürfen?
7. Soll es Demo-Daten geben?
8. Welche Lizenz erhält das GitHub-Projekt?
9. Soll die Anwendung später Avalonia-/Linux-fähig werden?
10. Soll eine spätere Web-API vorbereitet werden?

Empfehlung für den Start:

- WPF pragmatisch,
- SQLite + EF Core,
- Anhänge kopieren statt nur verlinken,
- Markdown ohne Vorschau starten,
- PDF erst später,
- Demo-Daten ja,
- MIT-Lizenz oder eigene SASD-Entscheidung,
- Web/API erst nach Version 1.0.

---

## 43. Erste konkrete GitHub-Issue-Struktur

Für den Projektstart können folgende Issues angelegt werden:

### Epic 1: Projektfundament

- Repository anlegen
- README initial erstellen
- Solution-Struktur anlegen
- WPF-App startfähig machen
- Domain/Application/Infrastructure-Projekte anlegen
- Testprojekte anlegen
- CI-Build optional vorbereiten

### Epic 2: Datenbank und Migration

- SQLite-Datenbank einrichten
- Migrationskonzept dokumentieren
- Basistabellen Provider/Course/Skill erstellen
- CreatedAt/UpdatedAt/PublicId-Konzept umsetzen
- Demo-Daten einbauen

### Epic 3: Kursverwaltung

- Kursliste UI
- Kursdetail UI
- Kurs anlegen/bearbeiten
- Kurs archivieren
- Kursstatus/Priorität
- Kursbewertung

### Epic 4: Skills und Beziehungen

- Skillverwaltung
- Kurs-Skill-Zuordnung
- Filter nach Skill
- Skillniveau

### Epic 5: Projekte und Bewerbungen

- Projektverwaltung
- Bewerbung/Stelle erfassen
- Anforderungen erfassen
- Skill-Gap-Grundansicht

### Epic 6: Links, Notizen, Inhalte

- Ressourcenlinks
- Kursmodule
- Notizen Markdown
- Sichtbarkeit

### Epic 7: Nachweise und Dateien

- Attachment-Service
- Nachweise
- Dateiablage
- Hash/Metadaten

### Epic 8: Export und Backup

- Markdown-Kursexport
- Markdown-Bewerbungsexport
- CSV-Export
- CSV-Import
- Backup-ZIP

### Epic 9: Dashboard und Aufgaben

- Lernaufgaben
- Journal
- Dashboard
- gespeicherte Ansichten optional

---

## 44. Definition of Done

Eine Funktion gilt als fertig, wenn:

- sie fachlich dem Pflichtenheft entspricht,
- sie in der UI erreichbar ist,
- Eingaben validiert werden,
- Fehler verständlich behandelt werden,
- relevante Tests vorhanden sind,
- Dokumentation ergänzt wurde,
- keine offensichtlichen Datenschutzprobleme bestehen,
- Build und Tests erfolgreich laufen,
- CHANGELOG oder Release-Notizen aktualisiert wurden.

---

## 45. Zusammenfassung

SASD-Training-Control soll als lokales, robustes und erweiterbares Programm entstehen, das externe Weiterbildung professionell verwaltbar macht.

Die erste Version konzentriert sich auf:

- Kurse,
- Anbieter,
- Skills,
- Projekte,
- Bewerbungen,
- Inhalte,
- Links,
- Notizen,
- Nachweise,
- Aufgaben,
- Journal,
- Suche/Filter,
- Export,
- Backup.

Die wichtigste fachliche Entscheidung lautet:

> Das System wird nicht als Lernplattform gebaut, sondern als persönliche und SASD-interne Qualifikations-, Kurs-, Link-, Wissens-, Nachweis- und Bewerbungsverwaltung.

Die wichtigste technische Entscheidung lautet:

> Version 1 wird als lokale C#/.NET-8-WPF-Anwendung mit SQLite-Datenbank, lokaler Dateiablage, Markdown-/CSV-Export und sauberer Backup-Funktion umgesetzt.

Damit entsteht ein realistisches, nützliches und gut erklärbares Portfolio-Projekt, das sowohl persönliche Weiterbildung als auch berufliche Positionierung unterstützt.

