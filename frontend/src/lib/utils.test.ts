// src/lib/utils.test.ts
import { cn } from './utils';

describe('cn utility function', () => {
    it('should merge class names correctly', () => {
        expect(cn('class1', 'class2')).toBe('class1 class2');
    });

    it('should handle conditional classes', () => {
        expect(cn('class1', true && 'class2', false && 'class3')).toBe('class1 class2');
    });

    it('should merge conflicting Tailwind classes', () => {
        expect(cn('px-2', 'px-4')).toBe('px-4');
    });

    it('should handle empty inputs', () => {
        expect(cn()).toBe('');
    });
});
