// src/hooks/useDiagrams.ts
import { useEffect, useCallback } from 'react';
import { useDiagramStore } from '@/stores/diagramStore';
import { apiService } from '@/services/api';
import { Diagram } from '@/types';

export function useDiagrams() {
    const {
        diagrams,
        isLoading,
        error,
        setLoading,
        setError,
        addDiagram,
        setCurrentDiagram,
    } = useDiagramStore();

    const fetchDiagrams = useCallback(async () => {
        try {
            setLoading(true);
            setError(null);
            const data = await apiService.getDiagrams() as Diagram[];
            data.forEach((diagram) => addDiagram(diagram));
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Failed to fetch diagrams');
        } finally {
            setLoading(false);
        }
    }, [setLoading, setError, addDiagram]);

    const createDiagram = async (diagramData: Omit<Diagram, 'id' | 'createdAt' | 'updatedAt'>) => {
        try {
            setLoading(true);
            setError(null);
            const newDiagram = await apiService.createDiagram(diagramData) as Diagram;
            addDiagram(newDiagram);
            setCurrentDiagram(newDiagram);
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Failed to create diagram');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchDiagrams();
    }, [fetchDiagrams]);

    return {
        diagrams,
        isLoading,
        error,
        fetchDiagrams,
        createDiagram,
    };
}
