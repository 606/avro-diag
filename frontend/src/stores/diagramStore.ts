// src/stores/diagramStore.ts
import { create } from 'zustand';
import { Diagram } from '@/types';

interface DiagramState {
    currentDiagram: Diagram | null;
    diagrams: Diagram[];
    isLoading: boolean;
    error: string | null;

    // Actions
    setCurrentDiagram: (diagram: Diagram | null) => void;
    updateDiagram: (id: string, updates: Partial<Diagram>) => void;
    addDiagram: (diagram: Diagram) => void;
    deleteDiagram: (id: string) => void;
    setLoading: (loading: boolean) => void;
    setError: (error: string | null) => void;
}

export const useDiagramStore = create<DiagramState>((set) => ({
    currentDiagram: null,
    diagrams: [],
    isLoading: false,
    error: null,

    setCurrentDiagram: (diagram) => set({ currentDiagram: diagram }),

    updateDiagram: (id, updates) => set((state) => ({
        diagrams: state.diagrams.map(d =>
            d.id === id ? { ...d, ...updates } : d
        ),
        currentDiagram: state.currentDiagram?.id === id
            ? { ...state.currentDiagram, ...updates }
            : state.currentDiagram
    })),

    addDiagram: (diagram) => set((state) => ({
        diagrams: [...state.diagrams, diagram]
    })),

    deleteDiagram: (id) => set((state) => ({
        diagrams: state.diagrams.filter(d => d.id !== id),
        currentDiagram: state.currentDiagram?.id === id ? null : state.currentDiagram
    })),

    setLoading: (loading) => set({ isLoading: loading }),

    setError: (error) => set({ error })
}));
