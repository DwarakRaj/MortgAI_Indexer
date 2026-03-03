import React, { useEffect, useState } from 'react';
import { FileUp, Database, CheckCircle, Clock, UploadCloud, ChevronRight, FileText, Download, BarChart2 } from 'lucide-react';
import { useDocStore } from './store/useDocStore';
import { clsx, type ClassValue } from 'clsx';
import { twMerge } from 'tailwind-merge';

// Helper for dynamic classes
function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

const App: React.FC = () => {
  const { documents, selectedDoc, fetchDocuments, uploadDocument, setSelectedDoc } = useDocStore();
  const [isUploading, setIsUploading] = useState(false);

  useEffect(() => {
    fetchDocuments();
    const interval = setInterval(() => fetchDocuments(), 5000); // Auto refresh
    return () => clearInterval(interval);
  }, []);

  const onFileUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files[0]) {
      setIsUploading(true);
      try {
        await uploadDocument(e.target.files[0]);
      } catch (err) {
        console.error(err);
      } finally {
        setIsUploading(false);
      }
    }
  };

  return (
    <div className="flex h-screen bg-slate-950 text-slate-100 font-sans overflow-hidden">
      {/* Sidebar */}
      <aside className="w-72 glass border-r border-slate-800 flex flex-col p-6 z-10 box-border">
        <div className="flex items-center gap-3 mb-12">
          <div className="w-10 h-10 bg-indigo-600 rounded-xl flex items-center justify-center shadow-lg shadow-indigo-500/20">
            <Database className="w-6 h-6 text-white" />
          </div>
          <h1 className="text-2xl font-bold bg-gradient-to-r from-white to-slate-400 bg-clip-text text-transparent">
            MortgAI <span className="text-xs align-top">TM</span>
          </h1>
        </div>

        <nav className="flex-1 space-y-4">
          <label className={cn(
            "flex items-center gap-3 px-4 py-3 rounded-xl cursor-pointer transition-all duration-300",
            isUploading ? "bg-indigo-600/20 text-indigo-400" : "bg-white/5 hover:bg-white/10"
          )}>
            <input type="file" className="hidden" accept=".pdf" onChange={onFileUpload} disabled={isUploading} />
            <UploadCloud className={cn("w-5 h-5", isUploading && "animate-bounce")} />
            <span className="font-medium">{isUploading ? 'Uploading...' : 'Upload PDF'}</span>
          </label>

          <div className="pt-8 opacity-50 uppercase text-[10px] tracking-[2px] font-bold px-4">Recents</div>
          <div className="space-y-1 overflow-y-auto pr-2 max-h-[400px]">
            {documents.map((doc) => (
              <button
                key={doc.id}
                onClick={() => setSelectedDoc(doc.id)}
                className={cn(
                  "w-full text-left px-4 py-3 rounded-xl flex items-center gap-3 transition-all duration-300 group",
                  selectedDoc?.id === doc.id ? "bg-indigo-600/20 border border-indigo-500/30" : "hover:bg-white/5"
                )}
              >
                <FileText className={cn("w-4 h-4", selectedDoc?.id === doc.id ? "text-indigo-400" : "text-slate-500")} />
                <div className="flex-1 truncate">
                  <p className="text-xs font-semibold truncate">{doc.fileName}</p>
                  <p className="text-[10px] text-slate-500 truncate">{doc.documentType || 'Unknown'}</p>
                </div>
                <ChevronRight className="w-3 h-3 opacity-0 group-hover:opacity-100 transition-opacity" />
              </button>
            ))}
          </div>
        </nav>

        <div className="mt-auto pt-6 border-t border-slate-800">
          <div className="flex items-center gap-3 px-4 py-2 opacity-60">
            <BarChart2 className="w-4 h-4" />
            <span className="text-xs font-medium uppercase tracking-wider">Logs & Status</span>
          </div>
        </div>
      </aside>

      {/* Main Content */}
      <main className="flex-1 h-screen overflow-y-auto p-12 relative flex flex-col gap-8 box-border">
        {/* Top Info Cards */}
        <div className="grid grid-cols-4 gap-6">
          <StatCard title="Total Files" value={documents.length} icon={<Database className="w-5 h-5 text-blue-400" />} />
          <StatCard title="Processed" value={documents.filter(d => d.status === 'Completed').length} icon={<CheckCircle className="w-5 h-5 text-emerald-400" />} />
          <StatCard title="Queue" value={documents.filter(d => d.status === 'Processing' || d.status === 'Pending').length} icon={<Clock className="w-5 h-5 text-amber-400" />} />
          <StatCard title="OCR Engine" value="Tesseract 5.x" status="online" icon={<Database className="w-5 h-5 text-indigo-400" />} />
        </div>

        {!selectedDoc ? (
          <div className="flex-1 flex flex-col items-center justify-center text-center p-20 glass rounded-3xl animate-in fade-in zoom-in duration-700">
            <div className="w-24 h-24 bg-indigo-600/10 rounded-full flex items-center justify-center mb-6">
              <FileUp className="w-10 h-10 text-indigo-400" />
            </div>
            <h2 className="text-4xl font-bold mb-4 gradient-text">Start your Mortgage Analysis</h2>
            <p className="text-slate-400 max-w-md mx-auto leading-relaxed">
              Upload a document to automatically classify it, extract mortgage fields, and run compliance rules.
            </p>
          </div>
        ) : (
          <div className="flex flex-col gap-8 animate-in slide-in-from-bottom-5 duration-500">
            {/* Doc Header */}
            <div className="flex justify-between items-end">
              <div>
                <h2 className="text-3xl font-bold mb-2 flex items-center gap-3">
                  {selectedDoc.fileName}
                  <span className={cn(
                    "text-[10px] px-2 py-0.5 rounded-full uppercase tracking-widest font-bold border",
                    selectedDoc.status === 'Completed' ? "bg-emerald-500/10 text-emerald-400 border-emerald-500/20" : "bg-amber-500/10 text-amber-400 border-amber-500/20"
                  )}>
                    {selectedDoc.status}
                  </span>
                </h2>
                <div className="flex gap-4 text-xs text-slate-500">
                  <span>Uploaded: {new Date(selectedDoc.uploadedAt).toLocaleString()}</span>
                  <span>Type: {selectedDoc.documentType}</span>
                  <span>Pages: {selectedDoc.pageCount}</span>
                </div>
              </div>
              <div className="flex gap-4">
                <a href={`http://localhost:5000/api/documents/${selectedDoc.id}/export/excel`} className="flex items-center gap-2 px-6 py-2.5 bg-emerald-600 hover:bg-emerald-500 transition-colors text-white rounded-xl text-sm font-semibold shadow-lg shadow-emerald-900/40 no-underline">
                  <Download className="w-4 h-4" />
                  Excel Report
                </a>
                <a href={`http://localhost:5000/api/documents/${selectedDoc.id}/export/word`} className="flex items-center gap-2 px-6 py-2.5 bg-blue-600 hover:bg-blue-500 transition-colors text-white rounded-xl text-sm font-semibold shadow-lg shadow-blue-900/40 no-underline">
                  <Download className="w-4 h-4" />
                  Word Document
                </a>
              </div>
            </div>

            {/* Data Grid */}
            <div className="grid grid-cols-12 gap-8">
              {/* Extracted Fields */}
              <div className="col-span-12 lg:col-span-7 flex flex-col gap-6">
                <div className="glass rounded-3xl p-8 border border-white/10 shadow-2xl backdrop-blur-xl">
                  <h3 className="text-lg font-bold mb-6 flex items-center gap-2">
                    <Database className="w-5 h-5 text-indigo-400" />
                    Extracted Merchant Data
                  </h3>
                  <div className="grid grid-cols-2 gap-4">
                    {selectedDoc.fields.map((field, idx) => (
                      <div key={idx} className="bg-slate-900/50 p-4 rounded-2xl border border-white/5 hover:border-indigo-500/30 transition-all duration-300 hover:bg-indigo-600/5 group">
                        <p className="text-[10px] uppercase tracking-wider text-slate-500 font-bold mb-1 group-hover:text-indigo-400 transition-colors">{field.key}</p>
                        <p className="text-sm font-semibold text-slate-200">{field.value || '-'}</p>
                      </div>
                    ))}
                  </div>
                </div>
              </div>

              {/* Rules and Page Info */}
              <div className="col-span-12 lg:col-span-5 flex flex-col gap-6">
                <div className="glass rounded-3xl p-8 border border-white/10 shadow-2xl overflow-hidden relative group">
                  <div className="absolute top-0 right-0 w-32 h-32 bg-indigo-500/10 blur-3xl rounded-full -mr-12 -mt-12 group-hover:bg-indigo-500/20 transition-all duration-700" />
                  <h3 className="text-lg font-bold mb-6 flex items-center gap-2">
                    <CheckCircle className="w-5 h-5 text-emerald-400" />
                    Compliance Rules
                  </h3>
                  <div className="space-y-4 relative z-10">
                    {selectedDoc.ruleResults.map((rule, idx) => (
                      <div key={idx} className="flex items-center justify-between p-4 bg-slate-900/80 rounded-2xl border border-white/5">
                        <div className="flex flex-col">
                          <span className="text-xs font-bold text-slate-200">{rule.ruleName}</span>
                          <span className="text-[10px] text-slate-500">{rule.message}</span>
                        </div>
                        <span className={cn(
                          "text-[9px] px-2 py-1 rounded-lg uppercase tracking-widest font-bold",
                          rule.isPassed ? "bg-emerald-500/20 text-emerald-400" : "bg-rose-500/20 text-rose-400"
                        )}>
                          {rule.isPassed ? 'Passed' : 'Failed'}
                        </span>
                      </div>
                    ))}
                    {selectedDoc.ruleResults.length === 0 && (
                      <p className="text-sm text-slate-500 italic">No rules applied to this document type.</p>
                    )}
                  </div>
                </div>

                <div className="glass rounded-3xl p-8 border border-white/10 shadow-2xl relative overflow-hidden group">
                  <div className="absolute inset-0 bg-gradient-to-br from-indigo-600/5 to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-700" />
                  <h3 className="text-lg font-bold mb-4 flex items-center gap-2">
                    <FileText className="w-5 h-5 text-blue-400" />
                    Page Statistics
                  </h3>
                  <div className="flex items-end gap-2">
                    <span className="text-5xl font-bold gradient-text">{selectedDoc.pageCount}</span>
                    <span className="text-slate-500 mb-2 font-medium">Total Pages Detected</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        )}
      </main>
    </div>
  );
};

const StatCard = ({ title, value, icon, status }: { title: string, value: string | number, icon: React.ReactNode, status?: string }) => (
  <div className="glass p-6 rounded-3xl border border-white/10 flex items-center gap-5 hover:border-slate-700 transition-all duration-300">
    <div className="w-12 h-12 rounded-2xl bg-white/5 flex items-center justify-center">
      {icon}
    </div>
    <div>
      <p className="text-[10px] uppercase font-bold text-slate-500 tracking-wider mb-0.5">{title}</p>
      <div className="flex items-center gap-2">
        <p className="text-xl font-bold">{value}</p>
        {status && <div className="w-2 h-2 rounded-full bg-emerald-500 animate-pulse shadow-lg shadow-emerald-500/50" />}
      </div>
    </div>
  </div>
);

export default App;
