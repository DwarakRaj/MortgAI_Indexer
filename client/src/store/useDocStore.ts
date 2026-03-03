import { create } from 'zustand';
import axios from 'axios';

const API_BASE = 'http://localhost:5000/api';

interface Document {
    id: string;
    fileName: string;
    documentType: string;
    status: string;
    pageCount: number;
    uploadedAt: string;
    processedAt?: string;
    fields: Array<{ key: string; value: string; dataType: string }>;
    ruleResults: Array<{ ruleName: string; isPassed: boolean; message: string }>;
}

interface DocStore {
    documents: Document[];
    loading: boolean;
    selectedDoc: Document | null;
    fetchDocuments: () => Promise<void>;
    uploadDocument: (file: File) => Promise<string>;
    setSelectedDoc: (id: string | null) => Promise<void>;
}

export const useDocStore = create<DocStore>((set, get) => ({
    documents: [],
    loading: false,
    selectedDoc: null,

    fetchDocuments: async () => {
        set({ loading: true });
        try {
            const resp = await axios.get(`${API_BASE}/documents`);
            set({ documents: resp.data, loading: false });
        } catch (e) {
            console.error(e);
            set({ loading: false });
        }
    },

    uploadDocument: async (file: File) => {
        const formData = new FormData();
        formData.append('file', file);
        const resp = await axios.post(`${API_BASE}/documents/upload`, formData);
        await get().fetchDocuments();
        return resp.data.documentId;
    },

    setSelectedDoc: async (id: string | null) => {
        if (!id) {
            set({ selectedDoc: null });
            return;
        }
        set({ loading: true });
        try {
            const resp = await axios.get(`${API_BASE}/documents/${id}`);
            set({ selectedDoc: resp.data, loading: false });
        } catch (e) {
            console.error(e);
            set({ loading: false });
        }
    }
}));
