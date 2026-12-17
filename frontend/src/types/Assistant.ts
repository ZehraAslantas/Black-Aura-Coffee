export interface AssistantMessage {
    role: "user" | "model";
    text: string;
}
export interface AssistantChatRequest {
    message: string;
    history: AssistantMessage[] | null;
}

export interface SuggestedProduct {
    id: number;
    name: string;
    categoryId: number;
}

export interface AssistantChatResponse {
    reply: string;
    remainingMessages: number;
    suggestedProducts: SuggestedProduct[];
}

export interface AssistantQuota {
    remainingMessages: number;
    dailyLimit: number;
}
