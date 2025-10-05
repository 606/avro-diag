# Feature Specification: Avro.Diagrams

**Feature Branch**: `001-avro-diagrams`
**Created**: 4 жовтня 2025 р.b
**Status**: Draft
**Input**: User description: "Avro.Diagrams (proj name: avro-diagrams)

Create an interactive whiteboard application for creating, editing, and collaborating on Mermaid.js diagrams with a modern, rich editing experience.

### Core Features

**Visual Editor**
- Real-time split-screen interface: code editor (left) and live diagram preview (right)
- Resizable panels with drag-and-drop functionality
- Inline visual editing: click diagram nodes/edges to edit properties directly in preview
- Visual node manipulation: drag nodes to reposition, resize shapes
- Context menu for quick actions (add node, delete, duplicate, style)
- Syntax highlighting with Monaco Editor or CodeMirror
- Auto-completion for Mermaid syntax (node types, edge styles, keywords)
- Error highlighting with inline diagnostics

**Diagram Management**
- Support all Mermaid diagram types: flowchart, sequence, class, state, ER, gantt, pie, journey, gitGraph, mindmap, timeline, architecture
- Multi-diagram workspace: tabs for managing multiple diagrams simultaneously
- Diagram templates library (common patterns: system architecture, user flows, database schemas)
- Export formats: SVG, PNG, PDF, and Mermaid markdown
- Import from .mmd files or markdown code blocks

**Collaboration & Sharing**
- Real-time collaborative editing (multiple cursors, presence indicators)
- Share diagrams via unique URLs with view/edit permissions
- Embed diagrams in external sites (iframe, responsive)
- Version history with diff visualization
- Comments on specific diagram elements

**Modern UX**
- Theme support: light/dark mode auto-detection
- Keyboard shortcuts for power users (Cmd+S save, Cmd+Z undo, etc)
- Responsive design: works on desktop, tablet, mobile
- Fullscreen mode for presentations
- Zoom and pan controls for large diagrams
- Minimap for navigation

### Technical Stack

**Frontend**
- Framework: Next.js 14+ with App Router
- UI Components: shadcn/ui (Radix UI primitives)
- Styling: Tailwind CSS
- Code Editor: Monaco Editor (VS Code editor)
- Diagram Rendering: Mermaid.js latest version
- State Management: Zustand
- Real-time: WebSocket
- Type Safety: TypeScript strict mode

**Backend**
- **Option B (C#)**: .NET 8+ with ASP.NET Core Minimal APIs, Entity Framework Core, PostgreSQL

**Infrastructure**
- Database: PostgreSQL for diagram storage and metadata
- File Storage: S3-compatible storage for exports
- Caching: Redis for sessions and real-time state
- Authentication: NextAuth.js or Auth0
- Deployment: Vercel (frontend), Docker containers (backend)

### User Experience Priorities

**Performance**
- Diagram preview updates within 100ms of code changes
- Support diagrams with 200+ nodes without lag
- Lazy loading for diagram history and templates
- Optimistic UI updates for all user actions

**Accessibility**
- WCAG 2.1 AA compliance
- Keyboard navigation for all features
- Screen reader support for diagram structure
- High contrast mode support

**Developer Experience**
- API-first design with OpenAPI/Swagger documentation
- Comprehensive unit and integration tests
- E2E testing with Playwright
- Monorepo structure with Turborepo
- Clean Architecture principles
- Pre-commit hooks with Husky

### What NOT to Include

- ❌ User authentication in MVP (use anonymous sessions with local storage)
- ❌ AI diagram generation (focus on manual editing excellence first)
- ❌ Custom diagram DSL (stick to standard Mermaid syntax)
- ❌ Native mobile apps (PWA is sufficient)
- ❌ Video/audio annotations
- ❌ Third-party integrations (Slack, Teams) in initial version

### Success Metrics

- Users can create a basic flowchart in under 2 minutes
- 95% of Mermaid syntax errors caught with helpful messages
- Zero data loss with auto-save every 30 seconds
- App loads in under 3 seconds on 4G connection
- Support 10 concurrent editors on single diagram

### Edge Cases to Handle

- Very large diagrams (500+ nodes)
- Malformed Mermaid syntax (graceful error recovery)
- Network interruptions during collaboration
- Conflicting edits in real-time mode
- Browser compatibility (Chrome, Firefox, Safari, Edge)
- Mobile touch interactions for pan/zoom

### Inspiration & References

- Mermaid Live Editor (mermaid.live) - baseline functionality
- Excalidraw - whiteboard UX patterns
- Figma - real-time collaboration
- VS Code - editor experience
- Linear - modern SaaS UI/UX"

## Clarifications

### Session 2025-10-04

- Q: Which backend option should be selected for the application? → A: B (C#/.NET 8+ with ASP.NET Core Minimal APIs, Entity Framework Core, PostgreSQL)
- Q: Which state management library should be used for the frontend? → A: Zustand
- Q: Which real-time communication protocol should be used? → A: WebSocket

## Execution Flow (main)
```
1. Parse user description from Input
   → If empty: ERROR "No feature description provided"
2. Extract key concepts from description
   → Identify: actors, actions, data, constraints
3. For each unclear aspect:
   → Mark with [NEEDS CLARIFICATION: specific question]
4. Fill User Scenarios & Testing section
   → If no clear user flow: ERROR "Cannot determine user scenarios"
5. Generate Functional Requirements
   → Each requirement must be testable
   → Mark ambiguous requirements
6. Identify Key Entities (if data involved)
7. Run Review Checklist
   → If any [NEEDS CLARIFICATION]: WARN "Spec has uncertainties"
   → If implementation details found: ERROR "Remove tech details"
8. Return: SUCCESS (spec ready for planning)
```

---

## ⚡ Quick Guidelines
- ✅ Focus on WHAT users need and WHY
- ❌ Avoid HOW to implement (no tech stack, APIs, code structure)
- 👥 Written for business stakeholders, not developers

### Section Requirements
- **Mandatory sections**: Must be completed for every feature
- **Optional sections**: Include only when relevant to the feature
- When a section doesn't apply, remove it entirely (don't leave as "N/A")

### For AI Generation
When creating this spec from a user prompt:
1. **Mark all ambiguities**: Use [NEEDS CLARIFICATION: specific question] for any assumption you'd need to make
2. **Don't guess**: If the prompt doesn't specify something (e.g., "login system" without auth method), mark it
3. **Think like a tester**: Every vague requirement should fail the "testable and unambiguous" checklist item
4. **Common underspecified areas**:
   - User types and permissions
   - Data retention/deletion policies
   - Performance targets and scale
   - Error handling behaviors
   - Integration requirements
   - Security/compliance needs

---

## User Scenarios & Testing *(mandatory)*

### Primary User Story
As a user, I want to create, edit, and collaborate on Mermaid.js diagrams using an interactive whiteboard application with a modern, rich editing experience, including real-time preview, visual editing, and collaborative features.

### Acceptance Scenarios
1. **Given** the user opens the application, **When** they type valid Mermaid code in the code editor, **Then** the diagram preview updates in real-time within 100ms.
2. **Given** a diagram is displayed in the preview, **When** the user clicks on a node or edge, **Then** they can edit its properties directly in the preview pane.
3. **Given** the user has a diagram open, **When** they drag a node in the preview, **Then** the node repositions and the code updates accordingly.
4. **Given** multiple users are collaborating on the same diagram, **When** one user makes a change, **Then** all users see the update with presence indicators and multiple cursors.
5. **Given** the user wants to share a diagram, **When** they generate a shareable URL, **Then** others can view or edit the diagram based on permissions.
6. **Given** the user has created a diagram, **When** they select an export format (SVG, PNG, PDF), **Then** the diagram is exported in that format.
7. **Given** the application is in fullscreen mode, **When** the user zooms or pans, **Then** the diagram scales and navigates smoothly with a minimap.
8. **Given** the user is on a mobile device, **When** they interact with the diagram, **Then** touch gestures for pan and zoom work properly.

### Edge Cases
- What happens when the diagram has 500+ nodes? The system must handle it without lag.
- How does the system handle malformed Mermaid syntax? It should provide graceful error recovery with helpful messages.
- What happens during network interruptions in collaboration? The system should handle offline edits and sync when reconnected.
- How are conflicting edits resolved in real-time mode? The system should merge changes or notify users of conflicts.
- What happens with browser compatibility issues? The application must work on Chrome, Firefox, Safari, and Edge.
- How does the system handle mobile touch interactions? Pan and zoom must be responsive on touch devices.

## Requirements *(mandatory)*

### Functional Requirements
- **FR-001**: System MUST provide a real-time split-screen interface with code editor on the left and live diagram preview on the right.
- **FR-002**: System MUST allow resizable panels with drag-and-drop functionality.
- **FR-003**: System MUST support inline visual editing by clicking diagram nodes/edges to edit properties directly in preview.
- **FR-004**: System MUST allow visual node manipulation: drag nodes to reposition and resize shapes.
- **FR-005**: System MUST provide a context menu for quick actions (add node, delete, duplicate, style).
- **FR-006**: System MUST provide syntax highlighting in the code editor.
- **FR-007**: System MUST provide auto-completion for Mermaid syntax (node types, edge styles, keywords).
- **FR-008**: System MUST provide error highlighting with inline diagnostics for Mermaid code.
- **FR-009**: System MUST support all Mermaid diagram types: flowchart, sequence, class, state, ER, gantt, pie, journey, gitGraph, mindmap, timeline, architecture.
- **FR-010**: System MUST provide a multi-diagram workspace with tabs for managing multiple diagrams simultaneously.
- **FR-011**: System MUST provide a diagram templates library with common patterns (system architecture, user flows, database schemas).
- **FR-012**: System MUST support export formats: SVG, PNG, PDF, and Mermaid markdown.
- **FR-013**: System MUST allow import from .mmd files or markdown code blocks.
- **FR-014**: System MUST support real-time collaborative editing with multiple cursors and presence indicators.
- **FR-015**: System MUST allow sharing diagrams via unique URLs with view/edit permissions.
- **FR-016**: System MUST allow embedding diagrams in external sites using iframe (responsive).
- **FR-017**: System MUST provide version history with diff visualization.
- **FR-018**: System MUST allow comments on specific diagram elements.
- **FR-019**: System MUST support theme switching: light/dark mode with auto-detection.
- **FR-020**: System MUST provide keyboard shortcuts for power users (save, undo, etc).
- **FR-021**: System MUST be responsive and work on desktop, tablet, and mobile devices.
- **FR-022**: System MUST provide fullscreen mode for presentations.
- **FR-023**: System MUST provide zoom and pan controls for large diagrams.
- **FR-024**: System MUST provide a minimap for navigation.
- **FR-025**: System MUST update diagram preview within 100ms of code changes.
- **FR-026**: System MUST support diagrams with 200+ nodes without lag.
- **FR-027**: System MUST provide lazy loading for diagram history and templates.
- **FR-028**: System MUST use optimistic UI updates for all user actions.
- **FR-029**: System MUST comply with WCAG 2.1 AA accessibility standards.
- **FR-030**: System MUST support keyboard navigation for all features.
- **FR-031**: System MUST provide screen reader support for diagram structure.
- **FR-032**: System MUST support high contrast mode.
- **FR-033**: System MUST auto-save diagrams every 30 seconds to prevent data loss.
- **FR-034**: System MUST allow users to create a basic flowchart in under 2 minutes.
- **FR-035**: System MUST catch 95% of Mermaid syntax errors with helpful messages.
- **FR-036**: System MUST load in under 3 seconds on 4G connection.
- **FR-037**: System MUST support 10 concurrent editors on a single diagram.
- **FR-038**: System MUST handle very large diagrams (500+ nodes) gracefully.
- **FR-039**: System MUST provide graceful error recovery for malformed Mermaid syntax.
- **FR-040**: System MUST handle network interruptions during collaboration.
- **FR-041**: System MUST resolve conflicting edits in real-time mode.
- **FR-042**: System MUST be compatible with Chrome, Firefox, Safari, and Edge browsers.
- **FR-043**: System MUST support mobile touch interactions for pan and zoom.

### Key Entities *(include if feature involves data)*
- **Diagram**: Represents a Mermaid diagram, including code content, metadata (title, type), and relationships to versions and comments.
- **User Session**: Represents an anonymous user session for MVP, with local storage for diagram data.
- **Comment**: Represents a comment attached to a specific diagram element, with author and timestamp.
- **Version**: Represents a snapshot of diagram changes, with diff information for history visualization.

---

## Review & Acceptance Checklist
*GATE: Automated checks run during main() execution*

### Content Quality
- [ ] No implementation details (languages, frameworks, APIs)
- [ ] Focused on user value and business needs
- [ ] Written for non-technical stakeholders
- [ ] All mandatory sections completed

### Requirement Completeness
- [ ] No [NEEDS CLARIFICATION] markers remain
- [ ] Requirements are testable and unambiguous
- [ ] Success criteria are measurable
- [ ] Scope is clearly bounded
- [ ] Dependencies and assumptions identified

---

## Execution Status
*Updated by main() during processing*

- [ ] User description parsed
- [ ] Key concepts extracted
- [ ] Ambiguities marked
- [ ] User scenarios defined
- [ ] Requirements generated
- [ ] Entities identified
- [ ] Review checklist passed

---
