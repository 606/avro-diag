// src/types/index.ts
export interface Diagram {
    id: string;
    title: string;
    content: string;
    type: DiagramType;
    createdAt: Date;
    updatedAt: Date;
    userId: string;
}

export interface User {
    id: string;
    email: string;
    name: string;
    avatar?: string;
}

export interface CollaborationSession {
    id: string;
    diagramId: string;
    participants: User[];
    isActive: boolean;
}

export type DiagramType =
    | 'flowchart'
    | 'sequence'
    | 'class'
    | 'state'
    | 'entity'
    | 'user-journey'
    | 'gantt'
    | 'pie'
    | 'quadrant'
    | 'requirement'
    | 'gitgraph'
    | 'c4'
    | 'mindmap'
    | 'timeline'
    | 'sankey'
    | 'block'
    | 'packet'
    | 'architecture';

export interface ExportOptions {
    format: 'png' | 'svg' | 'pdf' | 'json';
    theme?: 'default' | 'dark' | 'forest' | 'neutral';
    background?: string;
}
