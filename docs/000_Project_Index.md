# SASD-Training-Control - Project Documentation Index

This document is the entry point for all planning, architecture and implementation documents.

## 1. Requirements

| Document | Status | Description |
| --- | --- | --- |
| `docs/requirements/000_Open_Source_Tool_Function_Analysis.md` | Draft | Analysis of existing open-source tools and useful functions. |
| `docs/requirements/010_Lastenheft_SASD_Training_Control.md` | Draft | User-side requirements. |
| `docs/requirements/020_Pflichtenheft_SASD_Training_Control.md` | Draft | Technical specification. |
| `docs/traceability/010_Requirements_Traceability.md` | Draft | Mapping between requirements, design, implementation and tests. |

## 2. Architecture Decision Records

| ADR | Decision |
| --- | --- |
| `ADR-0001_Technology_Stack.md` | C# / .NET 8 / WPF / SQLite / xUnit. |
| `ADR-0002_AppData_And_File_Storage_Standard.md` | `%LocalAppData%\SASD-GmbH\SASD-Training-Control`. |
| `ADR-0003_Logging_And_User_Messages.md` | Separate technical logging from user-facing messages. |
| `ADR-0004_SQLite_JSON_And_Backup_Strategy.md` | SQLite for relational data, JSON for settings/exchange, ZIP for backups. |

## 3. Architecture

| Document | Description |
| --- | --- |
| `architecture/010_Architecture_Overview.md` | Overall structure and layering. |
| `architecture/020_Project_Structure.md` | Repository, solution and folder layout. |
| `architecture/030_Coding_Standards.md` | Naming, style, comments and maintainability rules. |
| `architecture/040_Path_And_Storage_Standard.md` | File system locations and path rules. |
| `architecture/050_Logging_User_Messages.md` | Logging levels, message types and redaction rules. |
| `architecture/060_Backup_Restore_Export.md` | Backup, restore, export and import concepts. |

## 4. Database

| Document | Description |
| --- | --- |
| `database/010_Data_Model.md` | Domain objects and relationships. |
| `database/020_SQLite_Schema_Draft.sql` | First implementation-oriented SQL schema. |
| `database/030_Migration_Strategy.md` | Schema versioning and migrations. |

## 5. Product and UI

| Document | Description |
| --- | --- |
| `product/040_UI_Concept.md` | Screens, navigation and views. |
| `product/050_Workflows.md` | Main workflows for course, link, certificate and application management. |
| `product/060_Report_Concept.md` | Planned reports and exports. |

## 6. Security, testing and operations

| Document | Description |
| --- | --- |
| `security/010_Security_Privacy_Baseline.md` | Local-first privacy and logging restrictions. |
| `testing/010_Test_Strategy.md` | Test layers and acceptance criteria. |
| `operations/010_AppData_Audit.md` | Auditing path consistency across SASD projects. |
| `roadmap/010_Release_Plan_V1.md` | Development phases and issue plan. |

## 7. Implementation starter

The repository includes a source skeleton under `src/` and tests under `tests/`. The skeleton is intentionally small. The first real development step should be to make the solution compile locally and then implement the storage/path/logging services according to the ADRs.
