# Open-Source-Programme für eine persönliche/SASD-Weiterbildungsverwaltung

**Stand:** 2026-07-03  
**Ziel:** Funktionsübersicht für Programme, mit denen O'Reilly-, LinkedIn-Learning-, Udemy-, Hersteller-, Dokumentations- und Projekt-Lernressourcen verwaltet werden können – ohne ein klassisches Schul-/LMS-Projekt daraus zu machen.

## 1. Einordnung

Du suchst keine Lernplattform, auf der du selbst Kurse für Schüler, Teilnehmer oder Kunden auslieferst. Du brauchst eher eine **Qualifikations-, Kurs-, Link- und Wissensverwaltung**:

- Kurse erfassen: Anbieter, Titel, Link, Status, Zeitaufwand, Priorität.
- Kurse kategorisieren: Projekt, Jobbewerbung, SASD-intern, Linux, C#, Datenbanken, KI, Security usw.
- Kursinhalte dokumentieren: Module, Kapitel, Lektionen, Stichpunkte, Notizen.
- Weiterführende Links verwalten: GitHub-Repos, Herstellerdoku, Blogartikel, Papers, Videos.
- Kommentare und Bewertungen festhalten: „zu basic“, „gut für Bewerbung“, „später wiederholen“.
- Nachweise speichern: Zertifikate, PDFs, Screenshots, Teilnahmebestätigungen.
- Bewerbungs- und Projektbezug herstellen: „Dieser Kurs hilft für Stelle X“ oder „dieser Kurs gehört zu Projekt Y“.

Die Programme lassen sich grob in sechs Klassen einteilen:

| Klasse | Hauptzweck | Geeignete Programme |
|---|---|---|
| No-Code-/Low-Code-Datenbank | strukturierte Weiterbildungsliste, Relationen, Status, Views | Baserow, Grist, NocoBase |
| Bookmark-/Archivverwaltung | Links sammeln, taggen, archivieren, wiederfinden | Linkwarden, Karakeep, linkding |
| Notiz-/PKM-System | Kursnotizen, Mitschriften, Kommentare, Wissensbasis | Joplin, TriliumNext |
| Wiki/Dokumentation | fertige Wissensseiten, Handbücher, strukturierte Dokumentation | BookStack, Docmost |
| Aufgaben-/Projektmanagement | Lernaufgaben, Fristen, Kanban, Roadmaps | Vikunja, OpenProject |
| Notion-/Miro-ähnliche Workspaces | Mischform aus Docs, Datenbanken, Boards, Whiteboards | AFFiNE, AppFlowy |
| LMS/Schulplattform | Kurse an Lernende ausliefern, Prüfungen, Zertifikate | Moodle, Frappe Learning, LearnHouse, ClassroomIO |

**Empfehlung für den Start:** Baserow als Hauptverwaltung. Ergänzend Linkwarden oder Karakeep für Links/Archivierung und Joplin oder TriliumNext für längere Lernnotizen.

---

## 2. Baserow

### Kurzprofil

Baserow ist eine Open-Source-No-Code-Datenbank und Application-Builder-Plattform. Es ist am ehesten eine offene Airtable-Alternative: Tabellen, Felder, Ansichten, Relationen, Formulare, Dashboards, Automationen, API und bei Bedarf Self-Hosting.

### Wichtige Funktionen

#### Datenbanken, Tabellen und strukturierte Datensätze

Baserow eignet sich sehr gut als **Haupttabelle für Weiterbildungen**. Du kannst eine Datenbank „SASD Training Control“ erstellen und darin Tabellen wie `Kurse`, `Anbieter`, `Skills`, `Projekte`, `Bewerbungen`, `Links`, `Kursinhalte`, `Notizen` und `Nachweise` führen. Jeder Kurs ist ein Datensatz mit Feldern wie Titel, Anbieter, Kurs-URL, Status, Aufwand, Priorität, Bewerbungsbezug und Nutzenbewertung.

#### Feldtypen für Weiterbildung

Nützlich sind insbesondere:

- Textfelder für Titel, Kurzbeschreibung und Anbietername.
- Langtextfelder für Kommentare, Zusammenfassungen und „warum ist der Kurs relevant?“.
- URL-Felder für O'Reilly-, LinkedIn-, Udemy-, GitHub- und Doku-Links.
- Single-Select-Felder für Status: geplant, begonnen, pausiert, abgeschlossen, verworfen.
- Multi-Select-Felder für Kategorien: Bewerbung, Projekt, SASD, Linux, C#, Security usw.
- Datumsfelder für Start, Zieltermin, Abschlussdatum und Wiedervorlage.
- Zahlenfelder für geschätzte Stunden, tatsächliche Stunden, Kosten und Nutzenbewertung.
- Dateifelder für Zertifikate, Screenshots, PDFs und Teilnahmebestätigungen.

#### Relationen zwischen Tabellen

Über „Link to table“-Felder kannst du echte Beziehungen abbilden. Ein Kurs kann mehreren Skills, Projekten oder Bewerbungen zugeordnet werden. Dadurch wird aus einer einfachen Liste ein kleines relationales Weiterbildungssystem. Beispiel: Ein O'Reilly-Kurs „Linux Performance“ gehört zu den Skills `Linux`, `Performance`, `Tracing`, passt zum Projekt `SASD Linux Client Management` und zur Bewerbung `Linux Engineer Darmstadt`.

#### Ansichten

Baserow unterstützt mehrere Sichtweisen auf dieselben Daten:

- Grid View: tabellarische Pflege aller Kurse.
- Kanban View: Kurse nach Status, z.B. geplant → läuft → abgeschlossen.
- Calendar View: Lerntermine, Fristen, Zertifikatsablauf oder Zieltermine.
- Gallery View: visuelle Darstellung, z.B. für Kurse mit Logos/Screenshots.
- Form View: Eingabeformular, um neue Kurslinks schnell zu erfassen.
- Timeline View: Verlauf einer Lernstrecke über mehrere Wochen oder Monate.

Für dich wäre eine Grid-Ansicht „Alle Kurse“, eine Kanban-Ansicht „Lernstatus“, eine Kalenderansicht „Zieltermine“ und eine gefilterte Ansicht „für aktuelle Bewerbungen“ sinnvoll.

#### Filter, Sortierung und Gruppierung

Du kannst Kurse nach Anbieter, Skill, Status, Priorität, Bewerbung oder Projekt filtern. Beispiele:

- „Alle begonnenen Linux-Kurse“.
- „Alle Kurse für Bewerbungen im Bereich Linux Engineer“.
- „Alle abgeschlossenen Kurse mit Zertifikat“.
- „Alle zu basic bewerteten Kurse ausblenden“.
- „Alle Kurse mit hoher Priorität und unter 10 Stunden Aufwand“.

#### Dashboards

Baserow hat einen Dashboard Builder. Für die Weiterbildungsverwaltung wären Kennzahlen denkbar:

- Anzahl geplanter, laufender und abgeschlossener Kurse.
- Kurse pro Skill-Bereich.
- Offene Kurse für aktuelle Bewerbungen.
- Zertifikate/Nachweise pro Jahr.
- Lernaufwand nach Monat oder Thema.

#### Formulare

Mit Form Views kannst du ein schnelles Eingabeformular bauen: „Neuen Kurs erfassen“. Das wäre praktisch, wenn du beim Stöbern auf O'Reilly oder LinkedIn Learning schnell einen Kurs speichern willst, ohne die komplette Tabelle zu öffnen.

#### Application Builder

Baserow kann auf Basis der Daten eigene Oberflächen bauen. Damit könntest du später eine kleine interne App erstellen:

- Startseite „Meine laufenden Kurse“.
- Seite „Kursdetails“.
- Seite „Kurse für Bewerbung X“.
- Seite „Nachweise/Zertifikate“.
- Seite „Skill-Gaps“.

Das wäre ein direkter Vorläufer für ein eigenes Projekt `SASD-Training-Control`.

#### API

Baserow erzeugt automatisch REST-API-Dokumentation für Datenbanken. Damit könnte später ein eigenes C#-, PHP- oder CLI-Tool Daten aus Baserow lesen oder schreiben. Für SASD wäre das interessant, wenn du später aus der Weiterbildungsverwaltung Reports erzeugst oder GitHub-Projekte mit Lernressourcen verknüpfst.

#### Berechtigungen und Self-Hosting

Für eine Ein-Personen-SASD ist das zunächst nicht entscheidend, aber grundsätzlich wichtig: Baserow kann selbst gehostet werden und bietet damit Kontrolle über Daten und Infrastruktur. Für Weiterbildung, Bewerbungen und persönliche Notizen ist das ein Datenschutzvorteil.

### Stärken für deinen Zweck

- Sehr guter Einstieg ohne Programmierung.
- Relationen passen perfekt zu Kursen, Skills, Projekten und Bewerbungen.
- Gute Balance zwischen Einfachheit und Struktur.
- Sehr gut als Prototyp für ein eigenes späteres Projekt.

### Grenzen

- Keine tiefgehende Notiz-App.
- Kein vollwertiges Dokumentations-Wiki.
- Keine automatische Archivierung von Webseiten wie Linkwarden/Karakeep.
- Bei sehr langen Kursmitschriften ist Joplin, TriliumNext oder BookStack besser.

---

## 3. Grist

### Kurzprofil

Grist ist eine Mischung aus Spreadsheet, relationaler Datenbank und kleiner Anwendungsoberfläche. Es eignet sich besonders, wenn du Daten gerne tabellarisch, mit Formeln und Auswertungen verwaltest.

### Wichtige Funktionen

#### Relationale Tabellen

Grist kann mehrere Tabellen in einem Dokument verwalten und diese über Referenzspalten verknüpfen. Für Weiterbildung bedeutet das: `Kurse`, `Skills`, `Anbieter`, `Bewerbungen` und `Projekte` können getrennte Tabellen sein, aber miteinander verbunden werden.

#### Spreadsheet-ähnliche Bedienung

Wenn du schnell Daten eintragen, filtern, sortieren und korrigieren willst, fühlt sich Grist vertrauter an als ein klassisches Datenbanksystem. Für „ich sammle erstmal 50 Kurse und sortiere später“ ist das angenehm.

#### Python-Formeln und Berechnungen

Grist unterstützt Formeln mit Spreadsheet- und Python-Charakter. Dadurch sind Auswertungen möglich:

- Nutzenfaktor = Bewerbungsrelevanz / Aufwand.
- Lernfortschritt in Prozent.
- automatisch berechnete Dringlichkeit aus Zieltermin und Priorität.
- Statusampel aus Deadline, Aufwand und Fortschritt.

#### Pages und Widgets

Grist-Dokumente können mehrere Seiten und Widgets enthalten. Dadurch kannst du aus denselben Daten unterschiedliche Oberflächen bauen:

- Kursliste.
- Anbieterübersicht.
- Skill-Matrix.
- Bewerbungs-Dashboard.
- Projektbezogene Lernübersicht.

#### Dashboards

Weil mehrere Widgets auf einer Seite kombiniert werden können, eignet sich Grist sehr gut für kleine Analyseansichten. Beispiel: Links eine Liste aktueller Bewerbungen, rechts automatisch die passenden Kurse und unten eine Skill-Gap-Tabelle.

#### Formulare

Grist kann Formulare für Dateneingabe bereitstellen. Damit kannst du einen neuen Kurs oder Link erfassen, ohne direkt in der Haupttabelle zu arbeiten.

#### Automationen

Grist bietet Automationen, die auf Datenänderungen reagieren können. Praktische Weiterbildungsszenarien:

- Wenn Status auf „abgeschlossen“ gesetzt wird, E-Mail/Notification auslösen.
- Wenn ein Kursziel in 7 Tagen fällig ist, Erinnerung erzeugen.
- Wenn ein neuer Kurs mit Kategorie „Bewerbung“ angelegt wird, einen Webhook an n8n senden.

#### API und Integrationen

Grist bietet APIs und Integrationsmöglichkeiten. Für SASD wäre das nützlich, wenn du später ein externes Tool oder Skript anschließen willst.

#### Zugriffskontrolle

Grist hat Zugriffskontrollfunktionen. Für dich allein ist das erst einmal zweitrangig, für eine spätere SASD-Nutzung aber relevant, falls z.B. Bewerbungsdaten und reine Lernnotizen unterschiedlich geschützt werden sollen.

### Stärken für deinen Zweck

- Stark für Tabellen, Berechnungen und Auswertungen.
- Gut für Skill-Gap-Analyse und Priorisierung.
- Sehr geeignet, wenn du „Excel, aber sauberer und relationaler“ willst.

### Grenzen

- Weniger „Business-App“-Gefühl als Baserow.
- Längere Kursnotizen wirken in Grist weniger natürlich.
- Für reine Linkarchivierung sind Linkwarden/Karakeep besser.

---

## 4. NocoBase

### Kurzprofil

NocoBase ist eine Open-Source-No-Code-/Low-Code-Plattform für interne Geschäftsanwendungen. Es ist mächtiger als Baserow/Grist, aber auch komplexer. Es eignet sich, wenn aus der Weiterbildungsverwaltung später ein echtes internes SASD-System mit Rollen, Formularen, Workflows, Historie und Dashboards werden soll.

### Wichtige Funktionen

#### Datenmodellierung mit Collections

NocoBase arbeitet datenmodellorientiert. Du würdest Collections wie `Courses`, `Providers`, `Skills`, `Projects`, `Applications`, `Evidence`, `LearningNotes` und `ExternalLinks` definieren. Beziehungen zwischen Collections sind möglich.

#### Formulare und Detailseiten

NocoBase ist stark darin, aus Datenmodellen automatisch Bedienoberflächen zu bauen:

- Formular „Kurs anlegen“.
- Detailseite „Kurs anzeigen“.
- Unterlisten für Module, Links, Notizen und Nachweise.
- Bearbeitungsansichten für Status, Priorität und Bewertung.

#### Rollen und Berechtigungen

NocoBase bietet rollenbasierte Zugriffskontrolle. Für spätere Szenarien könntest du trennen:

- Administrator: alles ändern.
- Leser: nur Kursdaten ansehen.
- Bewerbungsmodus: nur bewerbungsrelevante Kurse/Nachweise.
- Privatmodus: persönliche Notizen ausgeblendet.

#### Workflows

NocoBase hat eine Workflow-Engine. Praktische Beispiele:

- Wenn Kurs abgeschlossen wird, automatisch Nachweis anfordern.
- Wenn Bewerbungskategorie gesetzt wird, Kurs auf höhere Priorität setzen.
- Wenn Zertifikat älter als X Jahre ist, Wiedervorlage erzeugen.
- Wenn ein Kurs verworfen wird, Grund als Pflichtfeld verlangen.

#### Datenvisualisierung

NocoBase kann Charts und Dashboards bereitstellen. Denkbare Auswertungen:

- Kurse pro Skill.
- Lernfortschritt nach Monat.
- Bewerbungsrelevante Qualifikationen.
- Offene Nachweise.
- Abgeschlossene Kurse nach Anbieter.

#### Record History

Änderungshistorie ist für Qualifikationsdaten interessant: Wann wurde ein Kurs begonnen, abgeschlossen, neu bewertet oder einer Bewerbung zugeordnet?

#### Plugins

NocoBase ist plugin-orientiert. Je nach Edition/Pluginstand können zusätzliche Funktionen wie Import/Export, Workflows, Datenvisualisierung, Benachrichtigungen oder Dokumentdruck genutzt werden.

### Stärken für deinen Zweck

- Sehr gut, wenn du eine echte interne Anwendung bauen willst.
- Rollen, Workflows und Dashboards sind stärker als bei einfachen Bookmark-/Notiztools.
- Gute technische Inspiration für ein eigenes Projekt.

### Grenzen

- Für den Start wahrscheinlich zu groß.
- Mehr Betriebsaufwand als Baserow oder Grist.
- Du musst mehr Zeit in Datenmodell, Oberflächen und Workflows stecken.

---

## 5. Linkwarden

### Kurzprofil

Linkwarden ist ein self-hosted, open-source Bookmark-Manager zum Sammeln, Lesen, Annotieren und Archivieren von Webinhalten. Es ist kein Kursverwaltungssystem, aber sehr gut als **Link- und Quellenarchiv**.

### Wichtige Funktionen

#### Links sammeln

Du kannst Kursseiten, GitHub-Repositories, Dokumentationen, Blogartikel, Papers, Videos und Stellenanzeigen speichern. Für Weiterbildung ist das wichtig, weil viele Ressourcen später schwer wiederzufinden sind.

#### Collections

Links können in Sammlungen organisiert werden. Sinnvolle Sammlungen:

- O'Reilly Linux.
- LinkedIn Learning C#.
- Bewerbung Linux Engineer.
- SASD Linux Client Management.
- Datenbanken PostgreSQL/MariaDB.
- KI/LLM-Kurse.

#### Tags

Tags erlauben feinere Ordnung als Sammlungen. Beispiele:

- `linux`, `performance`, `ftrace`, `ebpf`.
- `csharp`, `wpf`, `winforms`.
- `bewerbung`, `projekt`, `zertifikat`, `grundlagen`, `advanced`.

#### Archivierung gegen Link-Rot

Linkwarden ist besonders interessant, weil gespeicherte Webseiten nicht nur als URL abgelegt werden, sondern Inhalte auch konserviert werden können, z.B. als Screenshot/PDF/lesbare Kopie. Für Kurs- und Bewerbungsarbeit ist das wertvoll, weil Kursseiten, Stellenanzeigen oder Blogartikel verschwinden können.

#### Lesen und Annotieren

Linkwarden ist nicht nur ein Bookmark-Friedhof. Es unterstützt Lesen/Annotieren, also den Übergang von „Link gespeichert“ zu „Inhalt ausgewertet“.

#### Zusammenarbeit und Sharing

Linkwarden unterstützt Team-/Kollaborationsszenarien. Für dich allein ist das optional, für SASD später aber denkbar, wenn du Sammlungen öffentlich oder halböffentlich teilen willst.

#### RSS-Feeds

Linkwarden kann RSS-Feeds verfolgen. Das wäre nützlich, wenn du neue Artikel von bestimmten Quellen automatisch in Sammlungen bekommst.

### Stärken für deinen Zweck

- Sehr stark für O'Reilly-/LinkedIn-/Doku-/GitHub-/Blog-Links.
- Archivierung schützt vor verschwundenen Quellen.
- Gute Ergänzung zu Baserow: Baserow verwaltet den Kurs, Linkwarden konserviert Quellen.

### Grenzen

- Kein gutes Statusmodell für Kurse.
- Keine saubere Skill-/Bewerbungs-/Projektmatrix.
- Lange Kursnotizen sind in Joplin/Trilium/BookStack besser.

---

## 6. Karakeep

### Kurzprofil

Karakeep, früher Hoarder, ist ein self-hostable „Bookmark Everything“-Tool für Links, Notizen, Bilder und PDFs mit Volltextsuche und AI-gestützter automatischer Tagging-/Zusammenfassungsfunktion.

### Wichtige Funktionen

#### Links, Notizen, Bilder und PDFs speichern

Karakeep ist breiter als ein reiner Bookmark-Manager. Du kannst nicht nur URLs, sondern auch einfache Notizen, Bilder und PDFs speichern. Für Weiterbildung bedeutet das: Kurslink, Screenshot, PDF-Skript und kurzer Kommentar können im selben System landen.

#### Automatisches Metadaten-Fetching

Karakeep kann Titel, Beschreibung und Bilder von Links automatisch abrufen. Das spart Arbeit beim Sammeln vieler Kurs- oder Dokumentationslinks.

#### Listen

Inhalte lassen sich in Listen sortieren. Beispiele:

- „Linux Performance später durcharbeiten“.
- „C# Bewerbungsvorbereitung“.
- „SASD Training Control Ideen“.
- „O'Reilly Advanced Kurse“.

#### Volltextsuche

Karakeep indexiert Inhalte für Volltextsuche. Das ist für große Linkmengen entscheidend: Du suchst später nicht nur nach dem Titel, sondern nach Begriffen im gespeicherten Inhalt.

#### AI-Tagging und Zusammenfassungen

Karakeep kann gespeicherte Inhalte mit KI automatisch taggen und zusammenfassen. Es unterstützt laut Projekt auch lokale Modelle über Ollama. Für dich wäre das spannend, weil du viele technische Links sammelst und nicht jeden sofort sauber verschlagworten möchtest.

#### Highlights

Textstellen können markiert werden. Das ist für Kursbegleitmaterial und Doku besonders nützlich: wichtige Befehle, Konzepte, Definitionen oder Architekturhinweise bleiben sichtbar.

#### RSS, Regeln, API und Webhooks

Karakeep bietet RSS-Import, Regel-Engine, API und Webhooks. Damit könntest du später automatisieren:

- neue Artikel aus bestimmten Feeds speichern,
- automatisch Tags setzen,
- relevante Links an Baserow/Grist übertragen,
- Lernressourcen aus E-Mails oder Browser-Erweiterungen einsammeln.

### Stärken für deinen Zweck

- Sehr gut, wenn du viele ungeordnete Lernressourcen sammelst.
- KI-Tagging kann beim Sortieren helfen.
- Volltextsuche und Highlights sind stark für Recherche.

### Grenzen

- Als Hauptverwaltung für Kurse zu unstrukturiert.
- Status, Bewerbungsbezug und Skill-Matrix sind nicht die Hauptstärke.
- KI-Funktionen müssen datenschutzbewusst betrieben werden, besonders bei Bewerbungs- oder persönlichen Notizen.

---

## 7. linkding

### Kurzprofil

linkding ist ein minimalistischer self-hosted Bookmark-Manager. Er ist kleiner und nüchterner als Linkwarden oder Karakeep.

### Wichtige Funktionen

#### Bookmarks speichern

linkding speichert Weblinks mit Titel, Beschreibung und URL. Es ist gut, wenn du schnell und unkompliziert technische Ressourcen sammeln willst.

#### Tags

Bookmarks können mit Tags organisiert werden. Für Weiterbildung wären Tags wie `oreilly`, `linkedin`, `linux`, `csharp`, `sql`, `bewerbung`, `sasd`, `advanced` sinnvoll.

#### Markdown-Notizen

linkding unterstützt Notizen zu Bookmarks. Damit kannst du kurze Bewertungen oder Kommentare speichern:

- „später anschauen“.
- „zu basic“.
- „gut für Bewerbung Haftpflichtkasse“.
- „passt zu Linux Client Management“.

#### Read-it-later

linkding kann als einfache Leseliste genutzt werden. Das passt gut, wenn du Ressourcen sammelst, aber nicht sofort durcharbeitest.

#### Archivierung

linkding kann Webseiten archivieren, z.B. lokal als HTML oder über Internet Archive. Es ist nicht so umfangreich wie Linkwarden, aber für einfache Linkkonservierung nützlich.

#### Import/Export

linkding unterstützt Import und Export im Netscape-Bookmark-HTML-Format. Das ist wichtig, wenn du vorhandene Browser-Bookmarks übernehmen oder wieder herausbekommen möchtest.

#### PWA und Browser-Erweiterung

Als Progressive Web App und mit Browser-Erweiterungen lässt sich linkding komfortabel im Alltag nutzen.

### Stärken für deinen Zweck

- Einfach, schnell, wenig Ballast.
- Gut für persönliche Linklisten.
- Geringerer Betriebsaufwand als komplexere Systeme.

### Grenzen

- Keine echte Kursverwaltung.
- Keine starke Archiv-/Annotierfunktion wie Linkwarden/Karakeep.
- Keine Relationen zu Projekten, Bewerbungen und Skills wie Baserow/Grist.

---

## 8. Joplin

### Kurzprofil

Joplin ist eine freie Open-Source-Notiz- und To-do-Anwendung. Es ist sehr gut für Kursnotizen, Mitschriften, Zusammenfassungen und persönliche Lernjournale geeignet.

### Wichtige Funktionen

#### Notizbücher und Unterstruktur

Joplin organisiert Notizen in Notizbüchern. Für Weiterbildung könntest du Notizbücher wie `Linux`, `C#`, `Datenbanken`, `KI`, `Bewerbungen`, `SASD-Projekte` oder `O'Reilly` anlegen.

#### Markdown-Notizen

Notizen werden in Markdown verwaltet. Das passt sehr gut zu deinem technischen Stil, weil du Codeblöcke, Listen, Überschriften, Links und kurze Dokumentationsbausteine sauber schreiben kannst.

#### Tags

Notizen können getaggt werden. Damit kann dieselbe Notiz mehreren Kontexten zugeordnet werden, z.B. `linux`, `performance`, `bewerbung`, `advanced`, `sasd-client-management`.

#### Volltextsuche

Joplin kann Notizen durchsuchen. Das ist für Kursmitschriften wichtig, wenn du später einen Befehl, ein Konzept oder einen Kursabschnitt wiederfinden willst.

#### Web Clipper

Mit Browser-Erweiterungen können Webseiten oder Screenshots als Notizen gespeichert werden. Das ist praktisch für Doku-Seiten, Blogartikel und Kursbegleitmaterial.

#### Anhänge und Medien

Joplin unterstützt Bilder, PDFs, Audio, Videos, mathematische Ausdrücke und Diagramme. Damit können Kurszertifikate, Screenshots, Skizzen oder PDF-Unterlagen direkt in Notizen eingebunden werden.

#### To-dos, Erinnerungen und Lernjournal

Joplin kann To-dos verwalten. Für Weiterbildung kann man daraus einfache Lernaufgaben machen:

- „Kapitel 3 zusammenfassen“.
- „Übung nachbauen“.
- „Zertifikat herunterladen“.
- „Kurs für Bewerbung in Lebenslauf einordnen“.

#### Synchronisation und Offline-First

Joplin arbeitet lokal und kann mit verschiedenen Diensten synchronisiert werden. End-to-End-Verschlüsselung ist verfügbar. Das ist gut für persönliche Lernnotizen und Bewerbungsbezug.

### Stärken für deinen Zweck

- Sehr gut für lange Kursnotizen.
- Markdown passt zu technischer Dokumentation.
- Offline nutzbar und relativ unabhängig.
- Gute Ergänzung zu Baserow: Baserow = Verwaltung, Joplin = Lerninhalt.

### Grenzen

- Keine relationale Kursdatenbank.
- Status, Anbieter, Skill-Gaps und Bewerbungsbezüge sind nur über Tags/Notizstruktur sauber machbar.
- Für Berichte und Auswertungen weniger geeignet als Baserow/Grist.

---

## 9. TriliumNext / Trilium Notes

### Kurzprofil

TriliumNext ist eine freie Open-Source-Anwendung für hierarchische Notizen und persönliche Wissensdatenbanken. Es ist mächtiger und technischer als Joplin, besonders bei großen, tief strukturierten Wissensbeständen.

### Wichtige Funktionen

#### Hierarchische Notizstruktur

Notizen können beliebig tief verschachtelt werden. Für Kurse ist das ideal:

- Linux Performance
  - ftrace
  - perf
  - bpftrace
  - flamegraphs
- C# Desktop
  - WPF
  - MVVM
  - Packaging

#### Note Cloning

Eine Notiz kann an mehreren Stellen im Baum auftauchen. Beispiel: Eine Notiz zu `ftrace` kann unter „Linux Performance“, „Kernel Debugging“ und „Bewerbung Linux Engineer“ erscheinen, ohne kopiert werden zu müssen.

#### Labels, Attribute und Relationen

Trilium hat ein starkes Attributsystem. Damit kannst du strukturierte Metadaten an Notizen hängen:

- `#anbieter=O'Reilly`
- `#status=begonnen`
- `#skill=Linux`
- `#bewerbung=Haftpflichtkasse`
- Relation: Kursnotiz verweist auf Projekt oder Skillnotiz.

Das kommt einer eigenen Wissensdatenbank näher als einfache Tags.

#### Promoted Attributes

Promoted Attributes können strukturierte Informationen sichtbarer machen. Für Weiterbildung könnte eine Kursnotiz dann Felder wie Anbieter, Dauer, Status, Priorität und Abschlussdatum direkt oben anzeigen.

#### Verschiedene Notiztypen

Trilium unterstützt unterschiedliche Notiztypen, z.B. Text, Code, Book Notes, Web View, Relation Map und weitere fortgeschrittene Strukturen. Für technische Weiterbildung sind besonders Code Notes und Diagramm-/Map-Funktionen interessant.

#### Relation Maps und Note Maps

Beziehungen zwischen Notizen können visualisiert werden. Das ist spannend für Skill-Mapping:

- Welche Kurse gehören zu Linux Performance?
- Welche Skills fehlen für Projekt X?
- Welche Kursnotizen hängen an einer Bewerbung?

#### Versionierung

Trilium unterstützt Versionierung/Revisionen. Für technische Notizen ist das nützlich, wenn du Lerninhalte über längere Zeit nacharbeitest.

#### Synchronisation mit eigenem Server

Trilium kann lokal genutzt und mit einem selbst gehosteten Server synchronisiert werden. Dadurch bleibt es eher unter eigener Kontrolle.

#### Verschlüsselung

Sensible Notizen können verschlüsselt werden. Das ist für Bewerbungsnotizen oder persönliche Bewertungen nützlich.

#### Scripting und Automatisierung

Trilium ist sehr anpassbar und unterstützt Scripting. Damit könntest du später spezielle Ansichten, Auswertungen oder Automationen für Weiterbildung bauen. Das ist mächtig, aber auch technischer.

### Stärken für deinen Zweck

- Sehr stark für tiefe technische Wissensbasis.
- Besser als Joplin, wenn du Metadaten, Relationen und visuelle Wissensstrukturen willst.
- Sehr passend für Linux-/C#-/Datenbank-Lernpfade.

### Grenzen

- Komplexer als Joplin.
- Als reine Kursverwaltung weniger übersichtlich als Baserow/Grist.
- Auswertungen wie „alle Kurse nach Bewerbungsrelevanz“ sind möglich, aber nicht so einfach wie in einer Datenbank.

---

## 10. BookStack

### Kurzprofil

BookStack ist eine einfache, selbst gehostete Wiki- und Dokumentationsplattform. Inhalte werden nach dem Modell `Shelves` → `Books` → `Chapters` → `Pages` organisiert.

### Wichtige Funktionen

#### Books, Chapters, Pages

Das Ordnungssystem passt sehr gut zu fertigen Lernunterlagen:

- Book: Linux Performance
  - Chapter: Tracing
    - Page: ftrace Grundlagen
    - Page: perf Beispiele
  - Chapter: Analyseberichte
- Book: C# Desktop Development
- Book: Bewerbungswissen Linux Engineer

#### Shelves

Shelves können Bücher übergeordnet gruppieren. Für SASD:

- Shelf „Weiterbildung“.
- Shelf „SASD-Projekte“.
- Shelf „Bewerbungsvorbereitung“.
- Shelf „Linux Administration“.

#### WYSIWYG- und Markdown-Editor

BookStack bietet einfache Bearbeitung von Seiten. Es ist gut, wenn du aus Kursnotizen später lesbare Dokumentation bauen willst.

#### Attachments

Dateien und Links können an Seiten gehängt werden. Für Weiterbildung sind das Zertifikate, Kurs-PDFs, Screenshots, Übungsdateien oder externe Quellen.

#### Suche

BookStack bietet Suchfunktionen über Inhalte. Für eine wachsende Wissensbibliothek ist das wichtig.

#### Rollen und Berechtigungen

BookStack erlaubt Berechtigungen auf verschiedenen Ebenen. Für dich allein zunächst egal, aber später für öffentliche/private Trennung wichtig.

#### Page-History/Revisionen

Änderungen an Dokumentationsseiten können nachvollzogen werden. Das hilft bei gepflegten Lernunterlagen.

#### REST API und Erweiterbarkeit

BookStack bietet API-/Erweiterungsmöglichkeiten. Damit könnte man später z.B. aus einer Kursverwaltung automatisch Seiten anlegen oder aktualisieren.

### Stärken für deinen Zweck

- Sehr gut für fertige, lesbare technische Dokumentation.
- Gut, wenn du aus Kursen „SASD-Wissensbücher“ machen willst.
- Verständliches Ordnungssystem.

### Grenzen

- Nicht ideal als Kursliste mit Status, Priorität und Bewerbungsbezug.
- Keine starke Linkarchivierung.
- Eher Wissensbibliothek als Weiterbildungssteuerung.

---

## 11. Vikunja

### Kurzprofil

Vikunja ist ein Open-Source-Taskmanager mit Listen, Kanban, Gantt, Tabellenansichten und Self-Hosting. Es ist kein Kursverwaltungssystem, aber gut für Lernaufgaben und Fristen.

### Wichtige Funktionen

#### Aufgaben und Projekte

Du kannst Kurse in Aufgaben zerlegen:

- „O'Reilly ftrace Kurs starten“.
- „Kapitel 1–3 ansehen“.
- „Übungen nachbauen“.
- „Notizen in Joplin übertragen“.
- „Zertifikat/Nachweis speichern“.

#### Listenansicht

Gut für einfache To-do-Listen, z.B. „Diese Woche lernen“.

#### Kanban

Kurse oder Lernaufgaben können durch Spalten wandern:

- Backlog.
- Geplant.
- In Arbeit.
- Nacharbeiten.
- Abgeschlossen.

#### Gantt

Für Lernplanung über Wochen ist Gantt interessant, z.B. wenn du vor einer Bewerbung oder einem Projektstart gezielt Themen durcharbeiten willst.

#### Tabellenansicht

Die Tabellenansicht erlaubt strukturiertere Aufgabenpflege. Sie ersetzt aber keine Baserow/Grist-Kursdatenbank.

#### Labels, Fälligkeiten, Erinnerungen

Labels und Erinnerungen helfen bei Priorisierung und Wiedervorlage. Beispiele:

- Label `bewerbung`.
- Label `linux-performance`.
- Fälligkeitsdatum „vor Gespräch vorbereiten“.
- Erinnerung „Kursnotizen nacharbeiten“.

#### Wiederkehrende Aufgaben

Nützlich für regelmäßige Lernroutinen:

- täglich 30 Minuten Linux Performance.
- wöchentlich Kursnotizen konsolidieren.
- monatlich Skill-Matrix aktualisieren.

#### Anhänge und Zusammenarbeit

Vikunja unterstützt Anhänge und Teamfunktionen. Für SASD allein eher Zusatznutzen.

### Stärken für deinen Zweck

- Sehr gut für Lernplanung und Umsetzungsdisziplin.
- Ergänzt Baserow/Joplin gut.
- Weniger schwergewichtig als OpenProject.

### Grenzen

- Keine gute Wissensdatenbank.
- Keine saubere Kurs-/Skill-/Bewerbungsrelation.
- Kein Bookmark-Archiv.

---

## 12. OpenProject

### Kurzprofil

OpenProject ist ein umfangreiches Open-Source-Projektmanagementsystem. Es ist für Teams, Projekte, Roadmaps, Aufgaben, Gantt, agile Boards, Zeit, Kosten, Meetings, Dokumente und Wikis gedacht.

### Wichtige Funktionen

#### Work Packages

Work Packages sind zentrale Arbeitseinheiten. Weiterbildung könnte als Projekt mit Arbeitspaketen modelliert werden:

- „Linux Performance Lernpfad“.
- „C# WPF Auffrischung“.
- „PostgreSQL Kurs durcharbeiten“.
- „Bewerbungsvorbereitung Haftpflichtkasse“.

#### Gantt und Roadmaps

OpenProject ist stark bei Terminplanung. Für umfangreiche Lernpfade mit Meilensteinen kann das sinnvoll sein.

#### Agile Boards

Kanban-/Scrum-artige Boards können Lernaufgaben visualisieren.

#### Wiki und Dokumente

OpenProject enthält Wiki-/Dokumentfunktionen. Für einfache Kursnotizen reicht das, aber BookStack/Joplin/Trilium sind als Wissenssysteme angenehmer.

#### Zeit- und Kostenerfassung

Für SASD kann das interessant sein, wenn du Weiterbildung betriebswirtschaftlich betrachten willst:

- Wie viele Stunden gingen in Linux, C#, Datenbanken?
- Welche Kosten hatte Weiterbildung pro Thema?
- Welche Kurse waren für Bewerbungen nützlich?

#### Meetings

Wenn Weiterbildung später mit Projektbesprechungen, Reviews oder Monatsplanung verbunden wird, kann OpenProject das abbilden.

#### Rollen, Rechte und Teamfunktionen

OpenProject ist stark bei Team-/Organisationsfunktionen. Für eine Ein-Personen-SASD ist das meistens zu groß.

### Stärken für deinen Zweck

- Gut für große Lern-/Projektpläne.
- Stark bei Roadmaps, Terminen, Zeit/Kosten.
- Professionell erklärbar im Enterprise-Umfeld.

### Grenzen

- Für eine reine Kurs- und Linkverwaltung überdimensioniert.
- Mehr Betriebs- und Pflegeaufwand.
- Wissensnotizen sind nicht die Hauptstärke.

---

## 13. Docmost

### Kurzprofil

Docmost ist eine moderne Open-Source-Wiki- und Dokumentationsplattform mit Echtzeit-Zusammenarbeit. Es ist als Alternative zu Confluence/Notion positioniert.

### Wichtige Funktionen

#### Team Spaces

Inhalte können in Bereiche gegliedert werden. Für dich wären Spaces denkbar:

- Weiterbildung.
- SASD-Projekte.
- Bewerbungen.
- Linux Administration.
- Datenbanken.

#### Kollaborativer Editor

Mehrere Nutzer können in Echtzeit an Seiten arbeiten. Für dich allein nicht entscheidend, aber für spätere SASD-/Team-Szenarien interessant.

#### Rich-Text-Inhalte

Docmost unterstützt moderne Dokumentationsseiten mit Tabellen, Callouts, Kommentaren, Diagrammen und visuellen Elementen. Das ist gut für Kurszusammenfassungen.

#### Inline-Kommentare

Kommentare direkt am Inhalt sind praktisch, wenn du eigene Bewertungen, offene Fragen oder „noch prüfen“-Hinweise notieren willst.

#### Diagramme

Docmost nennt Diagrammunterstützung, u.a. Draw.io, Excalidraw und Mermaid. Für technische Weiterbildung ist das nützlich: Architektur, Netzwerk, Ablaufdiagramme, Datenmodelle.

#### Page History

Änderungen können nachvollzogen werden. Gut für dokumentierte Lernfortschritte.

#### RBAC und Berechtigungen

Docmost bietet rollenbasierte Berechtigungen. Für spätere Team-/SASD-Nutzung interessant.

#### Page Verification

Docmost bietet Seitenverifikation/Review-Workflows. Das ist spannend, wenn du aus Kursnotizen später „geprüfte SASD-Dokumentation“ machen willst.

#### AI-Funktionen

Docmost bewirbt AI-Suche, Chat und Assistenten. Für Weiterbildung kann das helfen, über die eigene Wissensbasis Fragen zu stellen. Datenschutz und Self-Hosting-Konfiguration müssen dabei beachtet werden.

### Stärken für deinen Zweck

- Modernes Wiki mit guter UX.
- Gut für fertige Wissensseiten und technische Dokumentation.
- Interessant, wenn Zusammenarbeit oder Review wichtig wird.

### Grenzen

- Für strukturierte Kursverwaltung weniger stark als Baserow/Grist.
- Einige datenbankartige Funktionen können editionsabhängig sein.
- Für reine persönliche Notizen möglicherweise schwerer als Joplin.

---

## 14. AFFiNE

### Kurzprofil

AFFiNE ist ein Open-Source-Workspace, der Dokumente, Whiteboards, Datenbanken und AI in einem local-first Arbeitsbereich kombiniert. Es ist eher „Notion + Miro“ als klassische Kursverwaltung.

### Wichtige Funktionen

#### Dokumente

Du kannst Kursnotizen, Zusammenfassungen, Lernpläne und Projektideen in Dokumenten erfassen. Für technische Weiterbildung ist das gut, wenn du Text und Struktur kombinieren willst.

#### Whiteboards

AFFiNE ist stark, wenn du Lerninhalte visuell ordnen willst:

- Skill-Map Linux Engineer.
- Bewerbungsanforderungen vs. vorhandene Kenntnisse.
- Lernpfad als Diagramm.
- Architekturideen für SASD-Training-Control.

#### Datenbanken

AFFiNE bietet datenbankartige Strukturen. Damit lassen sich Kurse, Links oder Aufgaben verwalten. Für eine sehr klare relationale Kursverwaltung sind Baserow/Grist trotzdem besser.

#### Local-first

AFFiNE betont local-first. Für persönliche Lern- und Bewerbungsnotizen ist das attraktiv, weil Daten nicht zwingend zuerst in einer Cloud liegen müssen.

#### AI-Funktionen

AFFiNE integriert AI-Funktionen. Für Kursnotizen kann das beim Zusammenfassen, Strukturieren oder Fragen an eigene Inhalte helfen.

#### Templates und Workspace-Organisation

Als All-in-one-Workspace eignet sich AFFiNE, wenn du nicht mehrere Tools nutzen willst, sondern Kurse, Notizen, Whiteboards und Aufgaben grob zusammenhalten möchtest.

### Stärken für deinen Zweck

- Sehr gut für visuelle Lernplanung.
- Gut für Mischung aus Notizen, Boards und Datenbanken.
- Attraktiv als persönlicher Workspace.

### Grenzen

- Für belastbare Kursdatenbank weniger nüchtern als Baserow/Grist.
- Self-Hosting/Teamfunktionen und Lizenzen/Editionen sollten vor produktiver Nutzung genau geprüft werden.
- Kann vom Fokus ablenken, wenn du eigentlich nur eine saubere Verwaltung willst.

---

## 15. AppFlowy

### Kurzprofil

AppFlowy ist ein Open-Source-Workspace und Notion-Alternative für Projekte, Wikis, Aufgaben, Datenbanken und AI. Es setzt stark auf Datenkontrolle, Offline-Modus und Self-Hosting.

### Wichtige Funktionen

#### Dokumente und Wikis

AppFlowy kann Kursnotizen, Projektdokumentation, Lernpläne und Wissensseiten verwalten. Damit kann es Joplin/BookStack teilweise ersetzen, wenn du einen Notion-ähnlichen Stil willst.

#### Aufgaben und Projektseiten

Du kannst Lernaufgaben und Projekte direkt im Workspace führen:

- O'Reilly-Kurs durcharbeiten.
- Notizen nacharbeiten.
- Übungen bauen.
- Kurs für Bewerbung auswerten.

#### Datenbanken mit mehreren Ansichten

AppFlowy unterstützt datenbankartige Ansichten wie Grid, Board/Kanban, Calendar und Gallery. Für Kurse bedeutet das:

- Grid: Kursliste.
- Board: Statusverwaltung.
- Calendar: Lerntermine.
- Gallery: Kurskarten.

#### Offline-Modus

AppFlowy bietet 100% Offline-Modus mit lokaler Nutzung und Sync bei Bedarf. Das ist gut, wenn du nicht von permanenter Cloud-Verbindung abhängig sein willst.

#### Self-Hosting

AppFlowy kann selbst gehostet werden. Für Datenhoheit ist das interessant, allerdings ist der Betrieb eines kompletten Workspace-Stacks komplexer als eine einfache Desktop-Notizapp.

#### AI-Funktionen

AppFlowy bietet AI-Funktionen für Schreiben, Zusammenfassen und Fragen. Für Lernnotizen kann das nützlich sein, sollte aber bei persönlichen Daten bewusst konfiguriert werden.

#### Mobile und Cross-Platform

AppFlowy ist auf mehreren Plattformen verfügbar. Das hilft, wenn du Lernideen oder Links auch unterwegs erfassen willst.

### Stärken für deinen Zweck

- Gute All-in-one-Option für Notizen, Aufgaben und Datenbanken.
- Nützlich, wenn du Notion magst, aber Open Source/Self-Hosting willst.
- Für persönliche Weiterbildung alltagstauglich.

### Grenzen

- Für eine professionelle, klar relationale Weiterbildungsmatrix ist Baserow/Grist transparenter.
- Mehr Oberfläche und Workspace-Logik als nötig, wenn du nur Kurse verwalten willst.
- Self-Hosting ist nicht so trivial wie bei kleinen Tools.

---

## 16. Moodle

### Kurzprofil

Moodle ist ein großes Open-Source-Learning-Management-System. Es ist dafür gedacht, Kurse für Lernende zu erstellen und auszuliefern, nicht primär dafür, fremde Kurse für sich selbst zu verwalten.

### Typische Funktionen

- Kursräume anlegen.
- Teilnehmer und Rollen verwalten.
- Lernmaterial bereitstellen.
- Aufgaben, Quizze und Tests erstellen.
- Foren und Kommunikation nutzen.
- Bewertungen/Gradebook verwalten.
- Plugins und Integrationen einsetzen.
- Skalierbare Lernplattform für Schulen, Hochschulen und Organisationen betreiben.

### Warum für deinen Zweck eher nicht

Für deine Anforderung wäre Moodle zu schwergewichtig. Du willst O'Reilly-/LinkedIn-Kurse, Links, Notizen und Bewerbungsbezug verwalten, nicht selbst eine Schule oder Akademie betreiben.

---

## 17. Frappe Learning / Frappe LMS

### Kurzprofil

Frappe Learning ist eine Open-Source-LMS-Plattform zum Erstellen strukturierter Kurse mit Videos, Quizzes, Assignments, Batches, Fortschritt und Zertifikaten.

### Typische Funktionen

- Kurse erstellen.
- Videos, Quizzes und Assignments einbauen.
- Lernende in Batches/Gruppen organisieren.
- Fortschritt verfolgen.
- Zertifikate ausstellen.
- Kurse monetarisieren.
- Lernende mit Opportunities/Jobs verbinden.

### Warum für deinen Zweck eher nicht

Frappe Learning wäre interessant, wenn SASD eigene Schulungen verkaufen oder Mitarbeiter-/Kundentraining anbieten wollte. Für deine persönliche Verwaltung fremder Weiterbildungen ist es zu sehr auf Kursauslieferung ausgerichtet.

---

## 18. LearnHouse

### Kurzprofil

LearnHouse ist eine Open-Source-Lernplattform zum Erstellen, Strukturieren, Veröffentlichen und ggf. Monetarisieren von Kursen. Es bietet blockbasierte Inhalte, Kurse, Assignments, Discussions, Analytics und weitere Medienformen.

### Typische Funktionen

- Kurse und Module erstellen.
- Rich Content Blocks verwenden.
- Videos, Quizzes und Assignments einbauen.
- Collections/Bundles bilden.
- Diskussionen/Community-Funktionen nutzen.
- Analytics für Lernaktivität auswerten.
- Podcasts oder interaktive Elemente einsetzen.

### Warum für deinen Zweck eher nicht

LearnHouse ist eher ein Tool, wenn du selbst Kurse anbieten möchtest. Für deine interne Kurs-, Link- und Skillverwaltung ist Baserow/Grist plus Notiztool passender.

---

## 19. ClassroomIO

### Kurzprofil

ClassroomIO ist eine Open-Source-/Academy-Plattform für Kunden-, Partner-, Mitarbeiter- und Compliance-Training. Es ist stärker auf Kursauslieferung, Zertifikate, Cohorts, AI Course Builder und organisatorische Trainingsprogramme ausgerichtet.

### Typische Funktionen

- Kurse, Lessons, Exercises und Assignments verwalten.
- Teilnehmer bzw. Lernende einladen.
- Grading und Zertifikate erzeugen.
- Cohorts/Programme strukturieren.
- Compliance-Tracking mit Deadlines, Renewals und Waivers.
- AI Course Builder und AI Lesson Tutor nutzen.
- REST API, Webhooks und MCP für Integrationen.
- Custom Domains, Branding und Widgets verwenden.

### Warum für deinen Zweck eher nicht

ClassroomIO wäre interessant, wenn SASD später eine eigene kleine Academy oder Zertifizierung anbieten würde. Für deine aktuelle Aufgabe – externe Weiterbildungen, Links, Inhalte und Kommentare verwalten – ist es zu sehr LMS/Academy und zu wenig persönliche Qualifikationsdatenbank.

---

## 20. Funktionsmatrix für deinen konkreten Bedarf

| Funktion | Baserow | Grist | NocoBase | Linkwarden | Karakeep | linkding | Joplin | TriliumNext | BookStack | Vikunja | OpenProject | Docmost | AFFiNE | AppFlowy |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Kurse strukturiert verwalten | sehr gut | sehr gut | sehr gut | gering | mittel | gering | mittel | mittel | mittel | mittel | gut | mittel | mittel | gut |
| Anbieter/Skills/Projekte/Bewerbungen verknüpfen | sehr gut | sehr gut | sehr gut | gering | gering | gering | gering | gut | gering | gering | gut | mittel | mittel | mittel |
| Kursstatus abbilden | sehr gut | sehr gut | sehr gut | mittel | mittel | gering | mittel | mittel | gering | sehr gut | sehr gut | mittel | mittel | gut |
| Kursnotizen ausführlich schreiben | mittel | mittel | mittel | mittel | mittel | gering | sehr gut | sehr gut | sehr gut | gering | mittel | sehr gut | gut | gut |
| Links sammeln | gut | gut | gut | sehr gut | sehr gut | sehr gut | gut | gut | gut | gering | mittel | gut | gut | gut |
| Webseiten archivieren | gering | gering | gering | sehr gut | gut | mittel | mittel | mittel | gering | gering | gering | gering | gering | gering |
| Volltextsuche über Wissensbestand | mittel | mittel | mittel | gut | sehr gut | gut | gut | sehr gut | gut | mittel | mittel | gut | gut | gut |
| Zertifikate/Nachweise ablegen | gut | mittel | gut | mittel | gut | gering | gut | gut | gut | mittel | gut | gut | mittel | mittel |
| Lernaufgaben planen | mittel | mittel | gut | gering | gering | gering | mittel | mittel | gering | sehr gut | sehr gut | mittel | gut | gut |
| Auswertungen/Dashboards | gut | sehr gut | sehr gut | gering | mittel | gering | gering | mittel | gering | mittel | gut | mittel | mittel | mittel |
| Self-Hosting | ja | ja | ja | ja | ja | ja | optional/sync | ja | ja | ja | ja | ja | ja* | ja |
| Geeignet als Hauptverwaltung | sehr gut | sehr gut | gut, aber groß | nein | nein | nein | nein | nein | nein | nein | nein | nein | bedingt | bedingt |

\* Bei AFFiNE sollten Self-Hosting- und Lizenzbedingungen für Team-/Produktivbetrieb vor Einsatz genau geprüft werden.

---

## 21. Empfohlene Zielarchitektur für SASD-Training-Control als Arbeitsumgebung

### Minimaler Start

**Nur Baserow**

Tabellen:

1. `Kurse`
2. `Anbieter`
3. `Skills`
4. `Projekte`
5. `Bewerbungen`
6. `Links`
7. `Notizen`
8. `Nachweise`

Das reicht, um sofort mit echten O'Reilly-/LinkedIn-Kursen zu beginnen.

### Sauberer Arbeitsworkflow

**Baserow + Linkwarden + Joplin**

| Aufgabe | Tool |
|---|---|
| Kurs, Status, Anbieter, Skill, Bewerbung verwalten | Baserow |
| Kursseiten, Doku, GitHub-Repos und Artikel archivieren | Linkwarden |
| Ausführliche Mitschriften und Kurszusammenfassungen schreiben | Joplin |

### Recherchelastiger Workflow

**Baserow + Karakeep + TriliumNext**

| Aufgabe | Tool |
|---|---|
| Strukturierte Verwaltung | Baserow |
| Viele Links/PDFs/Artikel sammeln, durchsuchen, automatisch taggen | Karakeep |
| Tiefe technische Wissensbasis mit Relationen und Attributen | TriliumNext |

### Projektmanagement-lastiger Workflow

**Baserow + Vikunja**

| Aufgabe | Tool |
|---|---|
| Kurs- und Qualifikationsdatenbank | Baserow |
| Lernaufgaben, Fristen, Wochenplanung | Vikunja |

---

## 22. Vorschlag für das spätere eigene SASD-Projekt

Ein eigenes Projekt `SASD-Training-Control` könnte später diese Funktionen gezielt zusammenführen:

### Kernfunktionen

- Kurse verwalten.
- Anbieter verwalten.
- Links verwalten.
- Kursmodule/Kapitel verwalten.
- Notizen und Kommentare verwalten.
- Skill-Zuordnung.
- Projekt-Zuordnung.
- Bewerbungs-Zuordnung.
- Status und Priorität.
- Zertifikate/Nachweise.
- Wiedervorlage und Ablaufdaten.
- Export als Markdown/CSV/PDF.

### Erweiterte Funktionen

- Skill-Gap-Analyse pro Bewerbung.
- „Welche Weiterbildung hilft mir für diese Stelle?“-Ansicht.
- Bewertungsmodell: Nutzen, Aufwand, Aktualität, Tiefe.
- Lernjournal.
- Kursfortschritt.
- Link-Archiv-Integration.
- Import aus Baserow/Grist/CSV.
- Markdown-Export für GitHub-Dokumentation.
- Backup/Restore.

### Datenmodell-Idee

```text
Provider 1---n Course
Course n---m Skill
Course n---m Project
Course n---m JobApplication
Course 1---n CourseModule
Course 1---n CourseLink
Course 1---n CourseNote
Course 1---n Evidence
Skill n---m JobApplication
Project n---m Skill
```

### Start mit Fremdtool, später eigenes Projekt

Der klügste Weg wäre:

1. Baserow-Datenbank aufbauen.
2. 20–50 echte Kurse und Links einpflegen.
3. Nach 2–4 Wochen prüfen, welche Felder wirklich gebraucht werden.
4. Daraus Lastenheft/Pflichtenheft für `SASD-Training-Control` ableiten.
5. Erst dann eigene Software entwickeln.

---

## 23. Quellen

- Baserow: https://baserow.io/ ; https://baserow.io/user-docs ; https://baserow.io/user-docs/database-api ; https://baserow.io/user-docs/application-builder-overview
- Grist: https://www.getgrist.com/ ; https://github.com/gristlabs/grist-core ; https://support.getgrist.com/self-managed/ ; https://support.getgrist.com/page-widgets/ ; https://www.getgrist.com/automations/
- NocoBase: https://www.nocobase.com/ ; https://github.com/nocobase/nocobase ; https://docs.nocobase.com/guide/ ; https://docs.nocobase.com/plugins/
- Linkwarden: https://linkwarden.app/ ; https://github.com/linkwarden/linkwarden
- Karakeep: https://karakeep.app/ ; https://docs.karakeep.app/ ; https://github.com/karakeep-app/karakeep
- linkding: https://linkding.link/ ; https://github.com/sissbruecker/linkding
- Joplin: https://joplinapp.org/ ; https://joplinapp.org/help/
- TriliumNext / Trilium: https://triliumnotes.org/ ; https://github.com/TriliumNext/trilium ; https://docs.triliumnotes.org/ ; https://triliumnext.github.io/Docs/
- BookStack: https://www.bookstackapp.com/ ; https://www.bookstackapp.com/docs/user/ ; https://www.bookstackapp.com/docs/user/roles-and-permissions/
- Vikunja: https://vikunja.io/ ; https://vikunja.io/features/
- OpenProject: https://www.openproject.org/ ; https://github.com/opf/openproject
- Docmost: https://docmost.com/ ; https://docmost.com/docs/ ; https://github.com/docmost/docmost
- AFFiNE: https://affine.pro/ ; https://github.com/toeverything/affine ; https://docs.affine.pro/self-host-affine/
- AppFlowy: https://appflowy.com/ ; https://github.com/appflowy-io/appflowy
- Moodle: https://moodle.org/ ; https://moodle.com/products/lms/
- Frappe Learning: https://frappe.io/learning ; https://github.com/frappe/lms ; https://docs.frappelms.com/
- LearnHouse: https://www.learnhouse.app/ ; https://github.com/learnhouse/learnhouse
- ClassroomIO: https://classroomio.com/ ; https://github.com/classroomio/classroomio
