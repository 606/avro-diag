// src/services/api.ts
import { Diagram } from '@/types';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';

class ApiService {
    private async request<T>(
        endpoint: string,
        options: RequestInit = {}
    ): Promise<T> {
        const url = `${API_BASE_URL}${endpoint}`;

        const config: RequestInit = {
            headers: {
                'Content-Type': 'application/json',
                ...options.headers,
            },
            ...options,
        };

        const response = await fetch(url, config);

        if (!response.ok) {
            throw new Error(`API Error: ${response.status} ${response.statusText}`);
        }

        return response.json();
    }

    // Diagram endpoints
    async getDiagrams(): Promise<Diagram[]> {
        return this.request('/api/diagrams');
    }

    async getDiagram(id: string): Promise<Diagram> {
        return this.request(`/api/diagrams/${id}`);
    }

    async createDiagram(data: Omit<Diagram, 'id' | 'createdAt' | 'updatedAt'>): Promise<Diagram> {
        return this.request('/api/diagrams', {
            method: 'POST',
            body: JSON.stringify(data),
        });
    }

    async updateDiagram(id: string, data: Partial<Diagram>): Promise<Diagram> {
        return this.request(`/api/diagrams/${id}`, {
            method: 'PUT',
            body: JSON.stringify(data),
        });
    }

    async deleteDiagram(id: string): Promise<void> {
        return this.request(`/api/diagrams/${id}`, {
            method: 'DELETE',
        });
    }

    // Collaboration endpoints
    async joinCollaboration(diagramId: string): Promise<void> {
        return this.request(`/api/collaboration/${diagramId}/join`, {
            method: 'POST',
        });
    }

    async leaveCollaboration(diagramId: string): Promise<void> {
        return this.request(`/api/collaboration/${diagramId}/leave`, {
            method: 'POST',
        });
    }
}

export const apiService = new ApiService();
