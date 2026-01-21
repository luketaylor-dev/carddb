import { clearToken, getToken } from "@/lib/auth";

const defaultBaseUrl = "http://localhost:5189";

export type AuthResponse = {
  userId: string;
  token: string;
};

export type AuthMeResponse = {
  userId: string;
  email?: string | null;
};

export type YugiohCardDetails = {
  type: string;
  frameType: string;
  race: string;
  attribute?: string | null;
  level?: number | null;
  rank?: number | null;
  atk?: number | null;
  def?: number | null;
  link?: number | null;
  linkMarkers?: string | null;
  scale?: number | null;
  archetype?: string | null;
};

export type CardPrint = {
  id: string;
  cardSetId: string;
  setName: string;
  setCode: string;
  rarity?: string | null;
  rarityCode?: string | null;
  price?: number | null;
};

export type CardDetails = {
  id: string;
  gameType: number;
  name: string;
  externalId: string;
  description: string;
  imageUrl?: string | null;
  sourceUrl?: string | null;
  yugiohDetails?: YugiohCardDetails | null;
  prints: CardPrint[];
};

export type UserCard = {
  id: string;
  cardId: string;
  cardSetId?: string | null;
  cardPrintId?: string | null;
  quantity: number;
  cardName: string;
  cardSetName?: string | null;
  cardRarity?: string | null;
};

function getBaseUrl() {
  return process.env.NEXT_PUBLIC_API_BASE_URL ?? defaultBaseUrl;
}

async function request<T>(path: string, options: RequestInit = {}) {
  const baseUrl = getBaseUrl();
  const headers = new Headers(options.headers);
  headers.set("Content-Type", "application/json");

  const token = getToken();
  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const response = await fetch(`${baseUrl}${path}`, {
    ...options,
    headers,
  });

  if (!response.ok) {
    if (response.status === 401 || response.status === 403) {
      clearToken();
      throw new Error("Unauthorized. Please log in again.");
    }
    let message = `Request failed: ${response.status}`;
    try {
      const data = await response.json();
      if (Array.isArray(data)) {
        message = data.map((item) => item.description ?? item.code ?? "Error").join(", ");
      } else if (typeof data === "string") {
        message = data;
      } else if (data?.title || data?.detail) {
        message = data.title ?? data.detail;
      }
    } catch {
      // ignore parse errors
    }
    throw new Error(message);
  }

  if (response.status === 204) {
    return null as T;
  }

  return (await response.json()) as T;
}

export async function register(email: string, password: string) {
  return request<AuthResponse>("/auth/register", {
    method: "POST",
    body: JSON.stringify({ email, password }),
  });
}

export async function login(email: string, password: string) {
  return request<AuthResponse>("/auth/login", {
    method: "POST",
    body: JSON.stringify({ email, password }),
  });
}

export async function getCurrentUser() {
  return request<AuthMeResponse>("/auth/me");
}

export async function lookupCardByName(name: string) {
  const params = new URLSearchParams({ name });
  return request<CardDetails>(`/cards/lookup?${params.toString()}`);
}

export async function lookupCardById(id: string) {
  const params = new URLSearchParams({ id });
  return request<CardDetails>(`/cards/lookup?${params.toString()}`);
}

export async function getUserCards() {
  return request<UserCard[]>("/users/me/cards");
}

export async function addUserCard(cardId: string, cardPrintId: string | null, quantity: number) {
  return request<UserCard>("/users/me/cards", {
    method: "POST",
    body: JSON.stringify({ cardId, cardPrintId, quantity }),
  });
}
