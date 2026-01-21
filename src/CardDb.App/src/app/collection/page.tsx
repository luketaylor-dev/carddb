"use client";

import { useEffect, useReducer } from "react";
import { getUserCards, UserCard } from "@/lib/api-client";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

type State = {
  isLoading: boolean;
  data: UserCard[];
  error: string | null;
};

type Action =
  | { type: "loading" }
  | { type: "success"; data: UserCard[] }
  | { type: "error"; message: string };

const initialState: State = {
  isLoading: true,
  data: [],
  error: null,
};

function reducer(state: State, action: Action): State {
  switch (action.type) {
    case "loading":
      return { ...state, isLoading: true, error: null };
    case "success":
      return { isLoading: false, data: action.data, error: null };
    case "error":
      return { ...state, isLoading: false, error: action.message };
    default:
      return state;
  }
}

export default function CollectionPage() {
  const [state, dispatch] = useReducer(reducer, initialState);

  useEffect(() => {
    let isActive = true;
    dispatch({ type: "loading" });

    getUserCards()
      .then((data) => {
        if (isActive) {
          dispatch({ type: "success", data });
        }
      })
      .catch(() => {
        if (isActive) {
          dispatch({ type: "error", message: "Unable to load collection." });
        }
      });

    return () => {
      isActive = false;
    };
  }, []);

  return (
    <Card>
      <CardHeader>
        <CardTitle>My Collection</CardTitle>
        <CardDescription>Cards saved for your account.</CardDescription>
      </CardHeader>
      <CardContent>
        {state.error && <p className="text-sm text-destructive">{state.error}</p>}
        {state.isLoading ? (
          <p className="text-sm text-muted-foreground">Loading...</p>
        ) : (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Card</TableHead>
                <TableHead>Set</TableHead>
              <TableHead>Rarity</TableHead>
                <TableHead>Quantity</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {state.data.map((item) => (
                <TableRow key={item.id}>
                  <TableCell>{item.cardName}</TableCell>
                  <TableCell>{item.cardSetName ?? "-"}</TableCell>
                <TableCell>{item.cardRarity ?? "-"}</TableCell>
                  <TableCell>{item.quantity}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        )}
      </CardContent>
    </Card>
  );
}
