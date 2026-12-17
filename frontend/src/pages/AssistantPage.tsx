import { useEffect, useRef, useState } from "react";
import type { SubmitEvent } from "react";
import { Link } from "react-router";
import { getAssistantQuota, sendAssistantMessage } from "../services/api";
import type { AssistantMessage, AssistantQuota, SuggestedProduct } from "../types/Assistant";

interface ChatMessage extends AssistantMessage {
  suggestedProducts?: SuggestedProduct[];
}

const MAX_LENGTH = 500;
const MAX_HISTORY = 10;
const STARTERS = [
  "Tatlı bir şey önerir misin?",
  "Sütsüz bir kahve önerir misin?",
  "Sıcak havada ne içmeliyim?",
];

export default function AssistantPage() {
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [input, setInput] = useState("");
  const [quota, setQuota] = useState<AssistantQuota | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const bottomRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    getAssistantQuota()
      .then(setQuota)
      .catch(() => setError("Mesaj hakkın yüklenemedi."));
  }, []);

  useEffect(() => {
    bottomRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [messages, loading]);

  async function send(text: string) {
    const message = text.trim();
    if (!message || loading) return;

    const history = messages.slice(-MAX_HISTORY).map(m => ({ role: m.role, text: m.text }));

    setMessages(prev => [...prev, { role: "user", text: message }]);
    setInput("");
    setError(null);
    setLoading(true);

    try {
      const response = await sendAssistantMessage({ message, history });
      setMessages(prev => [...prev, { role: "model", text: response.reply, suggestedProducts: response.suggestedProducts }]);
      setQuota(prev => prev ? { ...prev, remainingMessages: response.remainingMessages } : prev);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Mesaj gönderilemedi.");
    } finally {
      setLoading(false);
    }
  }

  function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    send(input);
  }

  const noQuotaLeft = quota !== null && quota.remainingMessages <= 0;

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-md-10 col-lg-8">
        <div className="d-flex justify-content-between align-items-center mb-3">
          <h2 className="fs-3 fw-bold fst-italic mb-0">
            <i className="bi bi-stars me-2 aura-title"></i>AURA ASİSTAN
          </h2>
          {quota && (
            <span className="badge aura-badge fs-6">
              Bugün kalan: {quota.remainingMessages}/{quota.dailyLimit}
            </span>
          )}
        </div>

        <div className="card aura-card">
          <div className="card-body aura-chat" style={{ height: "60vh", overflowY: "auto" }}>
            {messages.length === 0 && (
              <div className="text-center text-white-50 mt-4">
                <i className="bi bi-stars display-5 aura-title d-block mb-2"></i>
                <p className="mb-3">Merhaba! Ben Aura. Menümüzden ne istediğini söyle, sana uygun bir şey önereyim.</p>
                <div className="d-flex flex-wrap justify-content-center gap-2">
                  {STARTERS.map(s => (
                    <button key={s} type="button" className="btn btn-aura-outline btn-sm" disabled={loading || noQuotaLeft} onClick={() => send(s)}>
                      {s}
                    </button>
                  ))}
                </div>
              </div>
            )}

            {messages.map((m, index) => (
              <div key={index} className={`d-flex mb-3 ${m.role === "user" ? "justify-content-end" : "justify-content-start"}`}>
                <div className={`p-3 rounded-3 ${m.role === "user" ? "aura-bubble-user" : "aura-bubble-model"}`} style={{ maxWidth: "80%", whiteSpace: "pre-wrap" }}>
                  {m.text}
                  {m.suggestedProducts && m.suggestedProducts.length > 0 && (
                    <div className="d-flex flex-wrap gap-2 mt-2">
                      {m.suggestedProducts.map(p => (
                        <Link key={p.id} to={`/menu/${p.categoryId}`} className="btn btn-sm btn-aura-outline">
                          <i className="bi bi-cup-hot me-1"></i>{p.name} · Menüde gör
                        </Link>
                      ))}
                    </div>
                  )}
                </div>
              </div>
            ))}

            {loading && (
              <div className="d-flex mb-3">
                <div className="p-3 rounded-3 aura-bubble-model text-white-50">
                  <span className="spinner-grow spinner-grow-sm me-2 aura-title"></span>Aura yazıyor...
                </div>
              </div>
            )}

            <div ref={bottomRef}></div>
          </div>

          <div className="card-footer aura-chat-footer">
            {error && <div className="alert alert-danger py-2">{error}</div>}
            <form onSubmit={handleSubmit} className="d-flex gap-2">
              <input
                className="form-control"
                placeholder={noQuotaLeft ? "Bugünkü mesaj hakkın doldu." : "Aura'ya bir şey sor..."}
                value={input}
                maxLength={MAX_LENGTH}
                disabled={loading || noQuotaLeft}
                onChange={e => setInput(e.target.value)}
              />
              <button type="submit" className="btn btn-aura" disabled={loading || noQuotaLeft || !input.trim()}>
                <i className="bi bi-send"></i>
              </button>
            </form>
            <small className="text-white-50 d-block mt-2">
              Aura önerilerini menüye ve önceki siparişlerinin ürün adlarına göre hazırlar. Kişisel bilgi paylaşma. Sohbet kaydedilmez, sayfa yenilenince silinir.
            </small>
          </div>
        </div>
      </div>
    </div>
  );
}