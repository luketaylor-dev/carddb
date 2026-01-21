const tokenKey = "carddb_token";
const authEvent = "carddb-auth";

export function getToken(): string | null {
  if (typeof window === "undefined") {
    return null;
  }

  return window.localStorage.getItem(tokenKey);
}

export function setToken(token: string) {
  if (typeof window === "undefined") {
    return;
  }

  window.localStorage.setItem(tokenKey, token);
  window.dispatchEvent(new Event(authEvent));
}

export function clearToken() {
  if (typeof window === "undefined") {
    return;
  }

  window.localStorage.removeItem(tokenKey);
  window.dispatchEvent(new Event(authEvent));
}

export function getAuthEventName() {
  return authEvent;
}
