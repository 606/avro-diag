# Tasks: Avro.Diagrams

**Input**: Design documents from `/specs/001-avro-diagrams/`
**Prerequisites**: plan.md (available), spec.md (available)

## Execution Flow (main)
```
1. Load plan.md from feature directory ✓
   → Extract: C# .NET 8, TypeScript 5.0+, Next.js 14+, PostgreSQL 16
   → Structure: Web application (frontend/ + backend/)
2. Load spec.md for requirements ✓
   → 43 functional requirements identified
   → Key entities: Diagram, User Session, Comment, Version
3. Generate tasks by category:
   → Setup: monorepo, dependencies, tooling
   → Tests: API contract tests, integration tests
   → Core: Backend (API, domain, infrastructure), Frontend (components, services)
   → Integration: Database, real-time (SignalR), storage
   → Polish: unit tests, performance, documentation
4. Apply task rules:
   → Different files = mark [P] for parallel
   → Same file = sequential (no [P])
   → Tests before implementation (TDD)
5. Number tasks sequentially (T001, T002...) ✓
6. Generate dependency graph ✓
7. Create parallel execution examples ✓
```

## Format: `[ID] [P?] Description`
- **[P]**: Can run in parallel (different files, no dependencies)
- Include exact file paths in descriptions

## Path Conventions
**Web app structure** (as per plan.md):
- Backend: `backend/src/` for API/domain/infrastructure, `backend/tests/` for tests
- Frontend: `frontend/src/` for components/pages/services, `frontend/tests/` for tests
- Root: Turborepo configuration, Docker Compose
- Backend projects: Avro.Diagrams.Domain, Avro.Diagrams.App, Avro.Diagrams.Infra, Avro.Diagrams.Api
- Frontend package: @avro/diagrams
- Component prefix: Avro (e.g., AvroEditor, AvroDiagramPreview)

## Phase 3.1: Setup & Infrastructure

### Monorepo & Project Initialization
- [x] T001 Initialize Turborepo monorepo structure with frontend and backend workspaces
- [x] T002 [P] Setup .NET 8 backend project with Clean Architecture structure (Domain/Application/Infrastructure/Api)
- [x] T003 [P] Setup Next.js 14+ frontend project with App Router and TypeScript strict mode
- [x] T004 Configure Docker Compose for local development (PostgreSQL, Redis, frontend, backend)

### Backend Dependencies & Tooling
- [x] T005 [P] Install backend NuGet packages: ASP.NET Core Minimal APIs, Entity Framework Core, MediatR, FluentValidation, Serilog, AutoMapper
- [x] T006 [P] Install SignalR for real-time communication
- [x] T007 [P] Configure Serilog with structured logging and enrichers
- [x] T008 [P] Setup xUnit test project with Moq and Testcontainers

### Frontend Dependencies & Tooling
- [x] T009 [P] Install frontend dependencies: shadcn/ui, Tailwind CSS, Zustand, Monaco Editor, Mermaid.js v11+
- [x] T010 [P] Configure Playwright for E2E testing
- [x] T011 [P] Setup ESLint, Prettier, and TypeScript configuration
- [x] T012 [P] Configure Husky pre-commit hooks

### Database & Configuration
- [x] T013 Setup PostgreSQL connection with Entity Framework Core
- [x] T014 Create EF Core DbContext with fluent configuration
- [x] T015 [P] Configure Options pattern for application settings
- [x] T016 [P] Configure Redis for caching and real-time state

## Phase 3.2: Backend Tests First (TDD) ⚠️ MUST COMPLETE BEFORE 3.3

### Domain Model Tests
- [x] T017 [P] Unit test Diagram entity validation in backend/src/Avro.Diagrams.Domain.Tests/Entities/DiagramTests.cs
- [x] T018 [P] Unit test Comment entity validation in backend/src/Avro.Diagrams.Domain.Tests/Entities/CommentTests.cs
- [x] T019 [P] Unit test Version entity validation in backend/src/Avro.Diagrams.Domain.Tests/Entities/VersionTests.cs

### API Contract Tests
- [x] T020 [P] Contract test POST /api/diagrams (create diagram) in backend/src/Avro.Diagrams.Contract.Tests/Controllers/DiagramsController/PostDiagramTests.cs
- [x] T021 [P] Contract test GET /api/diagrams/{id} in backend/src/Avro.Diagrams.Contract.Tests/Controllers/DiagramsController/GetDiagramTests.cs
- [x] T022 [P] Contract test PUT /api/diagrams/{id} (update diagram) in backend/src/Avro.Diagrams.Contract.Tests/Controllers/DiagramsController/PutDiagramTests.cs
- [x] T023 [P] Contract test DELETE /api/diagrams/{id} in backend/src/Avro.Diagrams.Contract.Tests/Controllers/DiagramsController/DeleteDiagramTests.cs
- [x] T024 [P] Contract test GET /api/diagrams (list diagrams) in backend/src/Avro.Diagrams.Contract.Tests/Controllers/DiagramsController/GetDiagramsTests.cs
- [x] T025 [P] Contract test POST /api/diagrams/{id}/versions in backend/src/Avro.Diagrams.Contract.Tests/Controllers/VersionsController/PostVersionTests.cs
- [x] T026 [P] Contract test GET /api/diagrams/{id}/versions in backend/src/Avro.Diagrams.Contract.Tests/Controllers/VersionsController/GetVersionsTests.cs
- [x] T027 [P] Contract test POST /api/diagrams/{id}/comments in backend/src/Avro.Diagrams.Contract.Tests/Controllers/CommentsController/PostCommentTests.cs
- [x] T028 [P] Contract test GET /api/diagrams/{id}/comments in backend/src/Avro.Diagrams.Contract.Tests/Controllers/CommentsController/GetCommentsTests.cs
- [x] T029 [P] Contract test POST /api/diagrams/{id}/export (SVG/PNG/PDF) in backend/src/Avro.Diagrams.Contract.Tests/Controllers/DiagramsController/ExportDiagramTests.cs

### Integration Tests
- [x] T030 [P] Integration test create and retrieve diagram flow in backend/src/Avro.Diagrams.Integration.Tests/DiagramFlowTests.cs
- [x] T031 [P] Integration test real-time collaboration with SignalR in backend/src/Avro.Diagrams.Integration.Tests/CollaborationTests.cs
- [x] T032 [P] Integration test version history and diff in backend/src/Avro.Diagrams.Integration.Tests/VersionHistoryTests.cs
- [x] T033 [P] Integration test diagram export formats in backend/src/Avro.Diagrams.Integration.Tests/ExportTests.cs
- [x] T034 [P] Integration test auto-save functionality in backend/src/Avro.Diagrams.Integration.Tests/AutoSaveTests.cs

## Phase 3.3: Backend Core Implementation (ONLY after tests are failing)

### Domain Layer (Pure C#)
- [x] T035 [P] Create Diagram entity in backend/src/Avro.Diagrams.Domain/Entities/Diagram.cs
- [x] T036 [P] Create Comment entity in backend/src/Avro.Diagrams.Domain/Entities/Comment.cs
- [x] T037 [P] Create Version entity in backend/src/Avro.Diagrams.Domain/Entities/Version.cs
- [x] T038 [P] Create DiagramType enum in backend/src/Avro.Diagrams.Domain/Enums/DiagramType.cs
- [x] T039 [P] Create ExportFormat enum in backend/src/Avro.Diagrams.Domain/Enums/ExportFormat.cs
- [x] T040 [P] Define IDiagramRepository interface in backend/src/Avro.Diagrams.Domain/Interfaces/IDiagramRepository.cs
- [x] T041 [P] Define IVersionRepository interface in backend/src/Avro.Diagrams.Domain/Interfaces/IVersionRepository.cs
- [x] T042 [P] Define ICommentRepository interface in backend/src/Avro.Diagrams.Domain/Interfaces/ICommentRepository.cs
- [x] T043 [P] Define IExportService interface in backend/src/Avro.Diagrams.Domain/Interfaces/IExportService.cs

### Application Layer (CQRS with MediatR)
- [x] T044 [P] Create CreateDiagramCommand with validator in backend/src/Avro.Diagrams.App/Commands/CreateDiagramCommand.cs
- [x] T045 [P] Create CreateDiagramCommandHandler in backend/src/Avro.Diagrams.App/Handlers/CreateDiagramCommandHandler.cs
- [x] T046 [P] Create UpdateDiagramCommand with validator in backend/src/Avro.Diagrams.App/Commands/UpdateDiagramCommand.cs
- [ ] T047 [P] Create UpdateDiagramCommandHandler in backend/src/Avro.Diagrams.App/Handlers/UpdateDiagramCommandHandler.cs
- [ ] T048 [P] Create DeleteDiagramCommand in backend/src/Avro.Diagrams.App/Commands/DeleteDiagramCommand.cs
- [ ] T049 [P] Create DeleteDiagramCommandHandler in backend/src/Avro.Diagrams.App/Handlers/DeleteDiagramCommandHandler.cs
- [ ] T050 [P] Create GetDiagramQuery in backend/src/Avro.Diagrams.App/Queries/GetDiagramQuery.cs
- [ ] T051 [P] Create GetDiagramQueryHandler in backend/src/Avro.Diagrams.App/Handlers/GetDiagramQueryHandler.cs
- [ ] T052 [P] Create ListDiagramsQuery in backend/src/Avro.Diagrams.App/Queries/ListDiagramsQuery.cs
- [ ] T053 [P] Create ListDiagramsQueryHandler in backend/src/Avro.Diagrams.App/Handlers/ListDiagramsQueryHandler.cs
- [ ] T054 [P] Create CreateVersionCommand in backend/src/Avro.Diagrams.App/Commands/CreateVersionCommand.cs
- [ ] T055 [P] Create CreateVersionCommandHandler in backend/src/Avro.Diagrams.App/Handlers/CreateVersionCommandHandler.cs
- [ ] T056 [P] Create CreateCommentCommand with validator in backend/src/Avro.Diagrams.App/Commands/CreateCommentCommand.cs
- [ ] T057 [P] Create CreateCommentCommandHandler in backend/src/Avro.Diagrams.App/Handlers/CreateCommentCommandHandler.cs
- [ ] T058 [P] Create ExportDiagramCommand in backend/src/Avro.Diagrams.App/Commands/ExportDiagramCommand.cs
- [ ] T059 [P] Create ExportDiagramCommandHandler in backend/src/Avro.Diagrams.App/Handlers/ExportDiagramCommandHandler.cs
- [ ] T060 [P] Create MediatR pipeline behavior for validation in backend/src/Avro.Diagrams.App/Behaviors/ValidationBehavior.cs
- [ ] T061 [P] Create MediatR pipeline behavior for logging in backend/src/Avro.Diagrams.App/Behaviors/LoggingBehavior.cs
- [ ] T062 [P] Create MediatR pipeline behavior for transactions in backend/src/Avro.Diagrams.App/Behaviors/TransactionBehavior.cs

### Infrastructure Layer
- [ ] T063 [P] Implement DiagramRepository with EF Core in backend/src/Avro.Diagrams.Infra/Repositories/DiagramRepository.cs
- [ ] T064 [P] Implement VersionRepository with EF Core in backend/src/Avro.Diagrams.Infra/Repositories/VersionRepository.cs
- [ ] T065 [P] Implement CommentRepository with EF Core in backend/src/Avro.Diagrams.Infra/Repositories/CommentRepository.cs
- [ ] T066 Configure EF Core fluent mappings for Diagram in backend/src/Avro.Diagrams.Infra/Configurations/DiagramConfiguration.cs
- [ ] T067 [P] Configure EF Core fluent mappings for Version in backend/src/Avro.Diagrams.Infra/Configurations/VersionConfiguration.cs
- [ ] T068 [P] Configure EF Core fluent mappings for Comment in backend/src/Avro.Diagrams.Infra/Configurations/CommentConfiguration.cs
- [ ] T069 Create initial EF Core migration for Diagram, Version, Comment entities
- [ ] T070 [P] Implement ExportService with strategy pattern (SVG, PNG, PDF) in backend/src/Avro.Diagrams.Infra/Services/ExportService.cs
- [ ] T071 [P] Implement SvgExportStrategy in backend/src/Avro.Diagrams.Infra/Services/Export/SvgExportStrategy.cs
- [ ] T072 [P] Implement PngExportStrategy in backend/src/Avro.Diagrams.Infra/Services/Export/PngExportStrategy.cs
- [ ] T073 [P] Implement PdfExportStrategy in backend/src/Avro.Diagrams.Infra/Services/Export/PdfExportStrategy.cs
- [ ] T074 [P] Implement S3StorageService for export file storage in backend/src/Avro.Diagrams.Infra/Services/S3StorageService.cs
- [x] T075 [P] Create SignalR DiagramHub for real-time collaboration in backend/src/Avro.Diagrams.Infra/Hubs/DiagramHub.cs

### Presentation Layer (Minimal APIs)
- [ ] T076 Create DiagramEndpoints with endpoint groups in backend/src/Avro.Diagrams.Api/Endpoints/DiagramEndpoints.cs
- [ ] T077 [P] Create VersionEndpoints in backend/src/Avro.Diagrams.Api/Endpoints/VersionEndpoints.cs
- [ ] T078 [P] Create CommentEndpoints in backend/src/Avro.Diagrams.Api/Endpoints/CommentEndpoints.cs
- [ ] T079 Configure dependency injection and services in backend/src/Avro.Diagrams.Api/Program.cs
- [ ] T080 Add global exception handling middleware in backend/src/Avro.Diagrams.Api/Middleware/ExceptionHandlerMiddleware.cs
- [ ] T081 [P] Add request logging middleware in backend/src/Avro.Diagrams.Api/Middleware/RequestLoggingMiddleware.cs
- [ ] T082 [P] Configure CORS for frontend origin in backend/src/Avro.Diagrams.Api/Program.cs
- [ ] T083 [P] Configure Swagger/OpenAPI documentation in backend/src/Avro.Diagrams.Api/Program.cs
- [x] T084 Map SignalR hub endpoints in backend/src/Avro.Diagrams.Api/Program.cs

## Phase 3.4: Frontend Tests First (TDD)

### Component Tests
- [ ] T085 [P] E2E test create diagram flow in frontend/tests/e2e/create-diagram.spec.ts
- [ ] T086 [P] E2E test edit diagram with live preview in frontend/tests/e2e/edit-diagram.spec.ts
- [ ] T087 [P] E2E test visual node manipulation in frontend/tests/e2e/visual-editing.spec.ts
- [ ] T088 [P] E2E test multi-diagram tabs in frontend/tests/e2e/multi-diagram.spec.ts
- [ ] T089 [P] E2E test real-time collaboration in frontend/tests/e2e/collaboration.spec.ts
- [ ] T090 [P] E2E test export diagram in frontend/tests/e2e/export-diagram.spec.ts
- [ ] T091 [P] E2E test version history in frontend/tests/e2e/version-history.spec.ts
- [ ] T092 [P] E2E test keyboard shortcuts in frontend/tests/e2e/keyboard-shortcuts.spec.ts
- [ ] T093 [P] E2E test accessibility compliance in frontend/tests/e2e/accessibility.spec.ts

## Phase 3.5: Frontend Core Implementation (ONLY after E2E tests are failing)

### State Management (Zustand)
- [ ] T094 [P] Create diagram store with Zustand in frontend/src/stores/diagramStore.ts
- [ ] T095 [P] Create collaboration store for real-time state in frontend/src/stores/collaborationStore.ts
- [ ] T096 [P] Create UI store for theme, panels, modals in frontend/src/stores/uiStore.ts

### Services
- [ ] T097 [P] Create DiagramService for API calls in frontend/src/services/diagramService.ts
- [ ] T098 [P] Create VersionService for API calls in frontend/src/services/versionService.ts
- [ ] T099 [P] Create CommentService for API calls in frontend/src/services/commentService.ts
- [ ] T100 [P] Create ExportService for diagram exports in frontend/src/services/exportService.ts
- [ ] T101 [P] Create WebSocketService for SignalR connection in frontend/src/services/websocketService.ts
- [ ] T102 [P] Create AutoSaveService with 30s interval in frontend/src/services/autoSaveService.ts
- [ ] T103 [P] Create MermaidValidationService for syntax checking in frontend/src/services/validationService.ts

### Core Components
- [ ] T104 Create main Editor layout component in frontend/src/components/Editor/EditorLayout.tsx
- [ ] T105 [P] Create ResizablePanels component with drag functionality in frontend/src/components/Editor/ResizablePanels.tsx
- [ ] T106 Create CodeEditor component with Monaco in frontend/src/components/Editor/CodeEditor.tsx
- [ ] T107 Add Mermaid syntax highlighting for Monaco in frontend/src/components/Editor/CodeEditor.tsx
- [ ] T108 Add auto-completion for Mermaid syntax in frontend/src/components/Editor/CodeEditor.tsx
- [ ] T109 [P] Create DiagramPreview component with Mermaid rendering in frontend/src/components/Editor/DiagramPreview.tsx
- [ ] T110 Add visual node manipulation (drag, resize) to DiagramPreview in frontend/src/components/Editor/DiagramPreview.tsx
- [ ] T111 [P] Create ContextMenu component for diagram actions in frontend/src/components/Editor/ContextMenu.tsx
- [ ] T112 [P] Create ErrorPanel component for syntax errors in frontend/src/components/Editor/ErrorPanel.tsx
- [ ] T113 [P] Create Minimap component for navigation in frontend/src/components/Editor/Minimap.tsx
- [ ] T114 [P] Create ZoomControls component in frontend/src/components/Editor/ZoomControls.tsx

### Diagram Management Components
- [ ] T115 [P] Create DiagramTabs component for multi-diagram workspace in frontend/src/components/Diagram/DiagramTabs.tsx
- [ ] T116 [P] Create TemplateLibrary component in frontend/src/components/Diagram/TemplateLibrary.tsx
- [ ] T117 [P] Create ExportDialog component in frontend/src/components/Diagram/ExportDialog.tsx
- [ ] T118 [P] Create ImportDialog component in frontend/src/components/Diagram/ImportDialog.tsx
- [ ] T119 [P] Create ShareDialog component with URL generation in frontend/src/components/Diagram/ShareDialog.tsx

### Collaboration Components
- [ ] T120 [P] Create CollaboratorsCursor component for real-time cursors in frontend/src/components/Collaboration/CollaboratorsCursor.tsx
- [ ] T121 [P] Create PresenceIndicators component in frontend/src/components/Collaboration/PresenceIndicators.tsx
- [ ] T122 [P] Create CommentsPanel component in frontend/src/components/Collaboration/CommentsPanel.tsx
- [ ] T123 [P] Create VersionHistory component with diff view in frontend/src/components/Collaboration/VersionHistory.tsx

### UI Components (shadcn/ui integration)
- [ ] T124 [P] Setup shadcn/ui components: Button, Dialog, Dropdown, Tabs, Tooltip in frontend/src/components/ui/
- [ ] T125 [P] Create ThemeProvider for light/dark mode in frontend/src/components/ThemeProvider.tsx
- [ ] T126 [P] Create KeyboardShortcuts component in frontend/src/components/KeyboardShortcuts.tsx
- [ ] T127 [P] Create FullscreenMode component in frontend/src/components/FullscreenMode.tsx

### Pages & Routing
- [ ] T128 Create main editor page in frontend/src/app/page.tsx
- [ ] T129 [P] Create shared diagram view page in frontend/src/app/share/[id]/page.tsx
- [ ] T130 [P] Create embed diagram page in frontend/src/app/embed/[id]/page.tsx
- [ ] T131 [P] Configure App Router with layouts in frontend/src/app/layout.tsx

### Hooks & Utilities
- [ ] T132 [P] Create useAutoSave hook in frontend/src/hooks/useAutoSave.ts
- [ ] T133 [P] Create useCollaboration hook in frontend/src/hooks/useCollaboration.ts
- [ ] T134 [P] Create useKeyboardShortcuts hook in frontend/src/hooks/useKeyboardShortcuts.ts
- [ ] T135 [P] Create useMermaidValidation hook in frontend/src/hooks/useMermaidValidation.ts
- [ ] T136 [P] Create useDebounce hook for preview updates in frontend/src/hooks/useDebounce.ts

## Phase 3.6: Integration & Cross-Cutting Concerns

### Backend Integration
- [ ] T137 Run EF Core migrations to create database schema
- [ ] T138 Test database connectivity and repository operations
- [ ] T139 Test SignalR real-time communication between backend and frontend
- [ ] T140 Configure Redis for session and collaboration state
- [ ] T141 Test S3-compatible storage for export files
- [ ] T142 Verify API endpoints with Swagger UI

### Frontend Integration
- [ ] T143 Connect frontend to backend API endpoints
- [ ] T144 Test WebSocket connection for real-time collaboration
- [ ] T145 Verify auto-save triggers every 30 seconds
- [ ] T146 Test diagram export (SVG, PNG, PDF) download flow
- [ ] T147 Test responsive design on mobile, tablet, desktop
- [ ] T148 Test touch gestures for pan/zoom on mobile

### Performance Optimization
- [ ] T149 Optimize Mermaid preview rendering to <100ms
- [ ] T150 Test diagram with 200+ nodes for performance
- [ ] T151 Test diagram with 500+ nodes for edge case handling
- [ ] T152 Implement lazy loading for diagram history
- [ ] T153 Implement lazy loading for template library
- [ ] T154 Optimize bundle size and code splitting for <3s load on 4G

### Error Handling & Resilience
- [ ] T155 Implement graceful error recovery for malformed Mermaid syntax
- [ ] T156 Handle network interruptions during collaboration
- [ ] T157 Implement conflict resolution for concurrent edits
- [ ] T158 Add retry logic for failed API calls
- [ ] T159 Add offline detection and user notification

## Phase 3.7: Polish & Documentation

### Testing & Quality Assurance
- [ ] T160 [P] Write unit tests for domain entities in backend/tests/Domain.Tests/
- [ ] T161 [P] Write unit tests for command handlers in backend/tests/Application.Tests/
- [ ] T162 [P] Write unit tests for query handlers in backend/tests/Application.Tests/
- [ ] T163 [P] Write unit tests for repositories in backend/tests/Infrastructure.Tests/
- [ ] T164 [P] Write unit tests for Zustand stores in frontend/tests/unit/stores/
- [ ] T165 [P] Write unit tests for services in frontend/tests/unit/services/
- [ ] T166 [P] Write unit tests for hooks in frontend/tests/unit/hooks/
- [ ] T167 Run full E2E test suite with Playwright
- [ ] T168 Verify WCAG 2.1 AA accessibility compliance
- [ ] T169 Test keyboard navigation for all features
- [ ] T170 Test screen reader support
- [ ] T171 Verify browser compatibility (Chrome, Firefox, Safari, Edge)
- [ ] T172 Performance test: diagram preview <100ms response
- [ ] T173 Performance test: support 10 concurrent editors
- [ ] T174 Load test: app loads <3s on 4G

### Documentation
- [ ] T175 [P] Create API documentation in backend/docs/api.md
- [ ] T176 [P] Create architecture documentation in backend/docs/architecture.md
- [ ] T177 [P] Create frontend component documentation in frontend/docs/components.md
- [ ] T178 [P] Create user guide in docs/user-guide.md
- [ ] T179 [P] Create deployment guide in docs/deployment.md
- [ ] T180 [P] Update README.md with project overview and setup instructions
- [ ] T181 [P] Create CONTRIBUTING.md with development guidelines

### Code Quality & Cleanup
- [ ] T182 Run linting on all backend files and fix issues
- [ ] T183 Run linting on all frontend files and fix issues
- [ ] T184 Remove code duplication (DRY principle)
- [ ] T185 Ensure all classes follow SOLID principles
- [ ] T186 Verify single responsibility per class/component
- [ ] T187 Review and optimize dependency injection registrations
- [ ] T188 Add missing XML documentation comments (backend)
- [ ] T189 Add missing JSDoc comments (frontend)

### Final Validation
- [ ] T190 Execute all acceptance scenarios from spec.md
- [ ] T191 Verify all 43 functional requirements (FR-001 to FR-043)
- [ ] T192 Test edge cases: 500+ nodes, malformed syntax, network issues, concurrent edits
- [ ] T193 Verify success metrics: create flowchart <2min, 95% error detection, zero data loss, <3s load, 10 concurrent editors
- [ ] T194 Perform security audit (CORS, input validation, XSS prevention)
- [ ] T195 Review and merge all feature branches

## Dependencies

### Critical Path
1. **Setup Phase** (T001-T016): Must complete before any implementation
   - T004 (Docker Compose) blocks T013 (PostgreSQL), T016 (Redis)
   - T002 (Backend project) blocks T005-T008 (Backend dependencies)
   - T003 (Frontend project) blocks T009-T012 (Frontend dependencies)

2. **Backend Tests** (T017-T034): Must complete before backend implementation
   - Domain tests (T017-T019) before domain entities (T035-T037)
   - Contract tests (T020-T029) before endpoints (T076-T078)
   - Integration tests (T030-T034) before integration phase (T137-T142)

3. **Backend Implementation** (T035-T084): Layer dependencies
   - Domain (T035-T043) blocks Application (T044-T062)
   - Application (T044-T062) blocks Infrastructure (T063-T075)
   - Infrastructure (T063-T075) blocks Api (T076-T084)
   - T069 (EF migrations) requires T035-T037, T066-T068

4. **Frontend Tests** (T085-T093): Must complete before frontend implementation
   - E2E tests define expected behavior for components

5. **Frontend Implementation** (T094-T136): Component dependencies
   - Stores (T094-T096) and Services (T097-T103) block components
   - T106-T108 (CodeEditor) blocks T109-T110 (DiagramPreview)
   - T104 (EditorLayout) requires T105-T114 (child components)

6. **Integration Phase** (T137-T159): Requires both frontend and backend complete
   - T137-T138 (Database) requires T069 (migrations)
   - T139 (SignalR) requires T075 (DiagramHub), T101 (WebSocketService)
   - T143 (API connection) requires T076-T084 (endpoints), T097-T100 (services)

7. **Polish Phase** (T160-T195): Final validation requires everything

### Parallel Execution Groups

**Group 1 - Project Setup** (can run together):
```
Task: "Setup .NET 8 backend project with Clean Architecture" → T002
Task: "Setup Next.js 14+ frontend project with App Router" → T003
```

**Group 2 - Backend Dependencies** (after T002):
```
Task: "Install backend NuGet packages" → T005
Task: "Install SignalR" → T006
Task: "Configure Serilog" → T007
Task: "Setup xUnit test project" → T008
```

**Group 3 - Frontend Dependencies** (after T003):
```
Task: "Install frontend dependencies" → T009
Task: "Configure Playwright" → T010
Task: "Setup ESLint and TypeScript" → T011
Task: "Configure Husky pre-commit hooks" → T012
```

**Group 4 - Domain Tests** (after T016):
```
Task: "Unit test Diagram entity validation" → T017
Task: "Unit test Comment entity validation" → T018
Task: "Unit test Version entity validation" → T019
```

**Group 5 - API Contract Tests** (after T016):
```
Task: "Contract test POST /api/diagrams" → T020
Task: "Contract test GET /api/diagrams/{id}" → T021
Task: "Contract test PUT /api/diagrams/{id}" → T022
Task: "Contract test DELETE /api/diagrams/{id}" → T023
Task: "Contract test GET /api/diagrams" → T024
Task: "Contract test POST /api/diagrams/{id}/versions" → T025
Task: "Contract test GET /api/diagrams/{id}/versions" → T026
Task: "Contract test POST /api/diagrams/{id}/comments" → T027
Task: "Contract test GET /api/diagrams/{id}/comments" → T028
Task: "Contract test POST /api/diagrams/{id}/export" → T029
```

**Group 6 - Integration Tests** (after T016):
```
Task: "Integration test create and retrieve diagram flow" → T030
Task: "Integration test real-time collaboration" → T031
Task: "Integration test version history and diff" → T032
Task: "Integration test diagram export formats" → T033
Task: "Integration test auto-save functionality" → T034
```

**Group 7 - Domain Entities** (after T017-T019 fail):
```
Task: "Create Diagram entity" → T035
Task: "Create Comment entity" → T036
Task: "Create Version entity" → T037
Task: "Create DiagramType enum" → T038
Task: "Create ExportFormat enum" → T039
```

**Group 8 - Domain Interfaces** (after T035-T039):
```
Task: "Define IDiagramRepository interface" → T040
Task: "Define IVersionRepository interface" → T041
Task: "Define ICommentRepository interface" → T042
Task: "Define IExportService interface" → T043
```

**Group 9 - CQRS Commands** (after T040-T043):
```
Task: "Create CreateDiagramCommand with validator" → T044
Task: "Create UpdateDiagramCommand with validator" → T046
Task: "Create DeleteDiagramCommand" → T048
Task: "Create GetDiagramQuery" → T050
Task: "Create ListDiagramsQuery" → T052
Task: "Create CreateVersionCommand" → T054
Task: "Create CreateCommentCommand with validator" → T056
Task: "Create ExportDiagramCommand" → T058
```

**Group 10 - E2E Tests** (after frontend setup):
```
Task: "E2E test create diagram flow" → T085
Task: "E2E test edit diagram with live preview" → T086
Task: "E2E test visual node manipulation" → T087
Task: "E2E test multi-diagram tabs" → T088
Task: "E2E test real-time collaboration" → T089
Task: "E2E test export diagram" → T090
Task: "E2E test version history" → T091
Task: "E2E test keyboard shortcuts" → T092
Task: "E2E test accessibility compliance" → T093
```

**Group 11 - Zustand Stores** (after E2E tests fail):
```
Task: "Create diagram store with Zustand" → T094
Task: "Create collaboration store for real-time state" → T095
Task: "Create UI store for theme, panels, modals" → T096
```

**Group 12 - Frontend Services** (after T094-T096):
```
Task: "Create DiagramService for API calls" → T097
Task: "Create VersionService for API calls" → T098
Task: "Create CommentService for API calls" → T099
Task: "Create ExportService for diagram exports" → T100
Task: "Create WebSocketService for SignalR connection" → T101
Task: "Create AutoSaveService with 30s interval" → T102
Task: "Create MermaidValidationService for syntax checking" → T103
```

**Group 13 - Documentation** (after implementation):
```
Task: "Create API documentation" → T175
Task: "Create architecture documentation" → T176
Task: "Create frontend component documentation" → T177
Task: "Create user guide" → T178
Task: "Create deployment guide" → T179
Task: "Update README.md" → T180
Task: "Create CONTRIBUTING.md" → T181
```

## Notes
- **TDD Approach**: All tests (T017-T034, T085-T093) MUST be written and MUST FAIL before implementation
- **[P] Marking**: Tasks marked [P] can run in parallel because they work on different files with no dependencies
- **Sequential Tasks**: Tasks without [P] have dependencies or modify shared files (e.g., T069 requires T066-T068)
- **Clean Architecture**: Strict layer dependencies: Domain → Application → Infrastructure → Api
- **File Organization**: One class/interface/enum per file, file name matches type name exactly
- **Commit Strategy**: Commit after each task or logical group of parallel tasks
- **Review Points**: After each phase, verify tests pass and requirements are met

## Validation Checklist
*GATE: Checked before considering tasks complete*

- [x] All functional requirements (FR-001 to FR-043) have corresponding tasks
- [x] All key entities (Diagram, Comment, Version) have model and repository tasks
- [x] All tests come before implementation (TDD approach)
- [x] Parallel tasks are truly independent (different files, no shared state)
- [x] Each task specifies exact file path
- [x] No task modifies same file as another [P] task
- [x] Backend follows Clean Architecture (Avro.Diagrams.Domain/Avro.Diagrams.App/Avro.Diagrams.Infra/Avro.Diagrams.Api)
- [x] Frontend follows component-based architecture with Zustand state management
- [x] CQRS pattern with MediatR applied to all commands and queries
- [x] SignalR integration for real-time collaboration
- [x] Export functionality with strategy pattern (SVG, PNG, PDF)
- [x] Performance, accessibility, and browser compatibility testing included
