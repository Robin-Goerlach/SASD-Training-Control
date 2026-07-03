# Data Model

## Design goal

The model must support structured management of training courses, learning resources, skills, projects, job applications and proof documents. It should avoid treating everything as a flat note or bookmark.

## Main entities

### Course

Represents a training activity such as an O'Reilly course, LinkedIn Learning course, Udemy course, book, vendor training, documentation path or self-study item.

Fields:

| Field | Meaning |
| --- | --- |
| `Id` | Internal identifier. |
| `Title` | Course or training title. |
| `ProviderId` | Link to provider. |
| `Url` | Main course URL if available. |
| `Description` | Short description. |
| `Status` | Planned, InProgress, Paused, Completed, Rejected, Archived. |
| `Priority` | Low, Medium, High, Critical. |
| `ProgressPercent` | 0 to 100. |
| `EstimatedHours` | Planned learning effort. |
| `LoggedHours` | Tracked learning effort. |
| `StartDate` | Optional start date. |
| `CompletedDate` | Optional completion date. |
| `Rating` | User rating after review. |
| `IsCertificateAvailable` | Whether there is proof/certificate. |
| `CreatedAtUtc` | Audit timestamp. |
| `UpdatedAtUtc` | Audit timestamp. |

### Provider

Represents O'Reilly, LinkedIn Learning, Udemy, Coursera, Microsoft Learn, Red Hat, book publishers or other sources.

Fields:

- name,
- provider type,
- website,
- subscription note,
- comment,
- active/archive flag.

### Skill

Represents a technical or professional skill.

Examples:

- Linux administration,
- Linux performance,
- C#/.NET,
- WPF,
- SQL,
- Git,
- DevOps,
- Security,
- AI/LLM,
- Documentation.

Fields:

- name,
- category,
- current level,
- target level,
- relevance,
- comment.

### Project

Represents a SASD project or portfolio area.

Examples:

- SASD-Prompt-Manager,
- LogSink,
- SASD-Workbench,
- TaskHost,
- SASD-Training-Control.

Fields:

- name,
- repository URL,
- status,
- description,
- notes.

### JobApplication

Represents a job application, project opportunity or target role.

Fields:

- company/customer,
- role title,
- source URL,
- status,
- required skills,
- matching courses,
- missing skills,
- notes,
- application date.

### LearningLink

Represents an external resource such as documentation, article, video, GitHub repository or course page.

Fields:

- title,
- URL,
- link type,
- description,
- comment,
- relevance,
- source/provider,
- archived flag,
- created/updated timestamps.

### LearningNote

Represents a note linked to a course, skill, project, job application or link.

Fields:

- title,
- body,
- note type,
- visibility,
- tags,
- linked object,
- created/updated timestamps.

### Certificate

Represents proof of completion or participation.

Fields:

- course ID,
- title,
- issuer,
- issue date,
- expiration date,
- credential URL,
- attachment ID,
- comment.

### LearningTask

Represents an actionable learning task.

Fields:

- title,
- description,
- related course/project/application,
- due date,
- priority,
- status,
- completed date.

### Attachment

Represents a file stored in the local attachment folder.

Fields:

- original file name,
- stored relative path,
- media type,
- size,
- SHA-256 hash if implemented,
- attachment type,
- linked object,
- created timestamp.

### Tag and Category

Tags provide flexible labeling. Categories provide more controlled classification.

Examples:

- `linux`,
- `csharp`,
- `bewerbung`,
- `sasd`,
- `security`,
- `sql`,
- `oreilly`,
- `linkedin-learning`.

## Important relationships

| Relationship | Type |
| --- | --- |
| Course -> Provider | many-to-one |
| Course -> Skill | many-to-many |
| Course -> Project | many-to-many |
| Course -> JobApplication | many-to-many |
| Course -> LearningLink | one-to-many or many-to-many |
| Course -> LearningNote | one-to-many |
| Course -> Certificate | one-to-many |
| Course -> LearningTask | one-to-many |
| Link -> Skill | many-to-many |
| Note -> Tag | many-to-many |
| Project -> Skill | many-to-many |
| JobApplication -> Skill | many-to-many |
| Certificate -> Attachment | zero/one-to-one |

## Status enums

### CourseStatus

```text
Planned
InProgress
Paused
Completed
Rejected
Archived
```

### Priority

```text
Low
Medium
High
Critical
```

### SkillLevel

```text
Unknown
Beginner
Developing
Solid
Strong
Expert
```

### NoteVisibility

```text
Private
Internal
Exportable
```

## MVP data model

Version 0.1 should implement at least:

- Provider,
- Course,
- Skill,
- CourseSkill,
- LearningLink,
- LearningNote,
- Certificate metadata,
- LearningTask.

Projects and job applications may be added in 0.2 if time is limited, but they are important enough to be part of the schema draft early.
