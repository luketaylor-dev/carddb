import { useEffect, useReducer } from "react";
import { getAuthEventName, getToken } from "@/lib/auth";
import { getCurrentUser } from "@/lib/api-client";

type State = {
  isAuthenticated: boolean;
  isReady: boolean;
};

type Action = { type: "ready"; isAuthenticated: boolean };

const initialState: State = { isAuthenticated: false, isReady: false };

function reducer(state: State, action: Action): State {
  if (action.type === "ready") {
    return { isAuthenticated: action.isAuthenticated, isReady: true };
  }

  return state;
}

export function useAuthStatus() {
  const [state, dispatch] = useReducer(reducer, initialState);

  useEffect(() => {
    let isActive = true;

    const syncAuth = async () => {
      const token = getToken();
      if (!token) {
        if (isActive) {
          dispatch({ type: "ready", isAuthenticated: false });
        }
        return;
      }

      try {
        await getCurrentUser();
        if (isActive) {
          dispatch({ type: "ready", isAuthenticated: true });
        }
      } catch {
        if (isActive) {
          dispatch({ type: "ready", isAuthenticated: false });
        }
      }
    };

    void syncAuth();

    const authEventName = getAuthEventName();
    const handleAuthEvent = () => {
      void syncAuth();
    };

    window.addEventListener("storage", handleAuthEvent);
    window.addEventListener(authEventName, handleAuthEvent);

    return () => {
      isActive = false;
      window.removeEventListener("storage", handleAuthEvent);
      window.removeEventListener(authEventName, handleAuthEvent);
    };
  }, []);

  return state;
}
