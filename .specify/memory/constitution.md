# [PROJECT_NAME] Constitution
<!-- Example: Spec Constitution, TaskFlow Constitution, etc. -->

## Core Principles

### [PRINCIPLE_1_NAME]
<!-- Example: I. Library-First -->
[PRINCIPLE_1_DESCRIPTION]
<!-- Example: Every feature starts as a standalone library; Libraries must be self-contained, independently testable, documented; Clear purpose required - no organizational-only libraries -->

### [PRINCIPLE_2_NAME]
<!-- Example: II. CLI Interface -->
[PRINCIPLE_2_DESCRIPTION]
<!-- Example: Every library exposes functionality via CLI; Text in/out protocol: stdin/args → stdout, errors → stderr; Support JSON + human-readable formats -->

### [PRINCIPLE_3_NAME]
<!-- Example: III. Test-First (NON-NEGOTIABLE) -->
[PRINCIPLE_3_DESCRIPTION]
<!-- Example: TDD mandatory: Tests written → User approved → Tests fail → Then implement; Red-Green-Refactor cycle strictly enforced -->

### [PRINCIPLE_4_NAME]
<!-- Example: IV. Integration Testing -->
[PRINCIPLE_4_DESCRIPTION]
<!-- Example: Focus areas requiring integration tests: New library contract tests, Contract changes, Inter-service communication, Shared schemas -->

### [PRINCIPLE_5_NAME]
<!-- Example: V. Observability, VI. Versioning & Breaking Changes, VII. Simplicity -->
[PRINCIPLE_5_DESCRIPTION]
<!-- Example: Text I/O ensures debuggability; Structured logging required; Or: MAJOR.MINOR.BUILD format; Or: Start simple, YAGNI principles -->

## Project Naming Conventions

All projects must follow these naming rules:

### C# Projects
- Use dot notation: Company.Product format (e.g., Avro.Diagrams)
- Root namespace matches project name exactly
- Layer projects: {Root}.Domain, {Root}.App, {Root}.Infra, {Root}.Api
- Test projects: {Project}.Tests (e.g., Avro.Diagrams.Domain.Tests)
- Solution file: {Root}.sln (e.g., Avro.Diagrams.sln)

### Namespace Structure
- Match folder structure: Avro.Diagrams.Domain.Entities for Domain/Entities folder
- No plural for layer names: use App, not Application
- Use Infra, not Infrastructure
- Use Api, not Presentation (for web API projects)

### Frontend Projects
- NPM scope: @avro/{project-name} (e.g., @avro/diagrams)
- Component prefix: Avro{ComponentName} (e.g., AvroDiagramEditor)
- Folder names: lowercase kebab-case (e.g., diagram-editor)

### Git & Folders
- Repository name: lowercase kebab-case (e.g., avro-diagrams)
- Branch names: feat/{ticket}-{description} or feat/{feature-name}
- Spec folder: specs/{number}-{kebab-case-name}

### File Naming
- C# files: PascalCase matching type name (Diagram.cs, IDiagramRepository.cs)
- TypeScript files: kebab-case for files (diagram-service.ts), PascalCase for components (DiagramEditor.tsx)
- One type per file (one class, one interface, one enum)

Apply these conventions to all /specify, /plan, and /tasks commands automatically.

## [SECTION_2_NAME]
<!-- Example: Additional Constraints, Security Requirements, Performance Standards, etc. -->

[SECTION_2_CONTENT]
<!-- Example: Technology stack requirements, compliance standards, deployment policies, etc. -->

## [SECTION_3_NAME]
<!-- Example: Development Workflow, Review Process, Quality Gates, etc. -->

[SECTION_3_CONTENT]
<!-- Example: Code review requirements, testing gates, deployment approval process, etc. -->

## Governance
<!-- Example: Constitution supersedes all other practices; Amendments require documentation, approval, migration plan -->

[GOVERNANCE_RULES]
<!-- Example: All PRs/reviews must verify compliance; Complexity must be justified; Use [GUIDANCE_FILE] for runtime development guidance -->

**Version**: [CONSTITUTION_VERSION] | **Ratified**: [RATIFICATION_DATE] | **Last Amended**: [LAST_AMENDED_DATE]
<!-- Example: Version: 2.1.1 | Ratified: 2025-06-13 | Last Amended: 2025-07-16 -->
