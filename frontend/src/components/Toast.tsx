import { useEffect } from "react";

export type ToastKind = "success" | "error";

export interface ToastState {
  message: string;
  kind: ToastKind;
}

interface ToastProps {
  toast: ToastState | null;
  onDismiss: () => void;
  durationMs?: number;
}

const STYLES: Record<ToastKind, string> = {
  success: "bg-green-600 text-white",
  error: "bg-red-600 text-white",
};

export function Toast({ toast, onDismiss, durationMs = 3000 }: ToastProps) {
  useEffect(() => {
    if (!toast) return;
    const id = window.setTimeout(onDismiss, durationMs);
    return () => window.clearTimeout(id);
  }, [toast, durationMs, onDismiss]);

  if (!toast) return null;

  return (
    <div
      role="status"
      aria-live="polite"
      className="fixed top-4 right-4 z-[60] max-w-sm"
    >
      <div
        className={`flex items-start gap-3 px-4 py-3 rounded-lg shadow-lg ${STYLES[toast.kind]}`}
      >
        <span className="text-sm font-medium flex-1">{toast.message}</span>
        <button
          onClick={onDismiss}
          aria-label="Dismiss"
          className="text-white/80 hover:text-white leading-none"
        >
          ×
        </button>
      </div>
    </div>
  );
}
