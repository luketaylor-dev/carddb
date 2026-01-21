"use client";

import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuthStatus } from "@/lib/use-auth-status";

export default function Home() {
  const { isAuthenticated, isReady } = useAuthStatus();

  return (
    <div className="grid gap-6 md:grid-cols-2">
      <Card>
        <CardHeader>
          <CardTitle>Search Yu-Gi-Oh! cards</CardTitle>
          <CardDescription>
            Look up cards by name or id and cache them locally.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <Button asChild>
            <a href="/search">Go to Search</a>
          </Button>
        </CardContent>
      </Card>
      <Card>
        <CardHeader>
          <CardTitle>Track your collection</CardTitle>
          <CardDescription>
            View your saved cards, quantities, and set information.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <Button asChild variant="secondary">
            <a href="/collection">View Collection</a>
          </Button>
        </CardContent>
      </Card>
      {isReady && !isAuthenticated && (
        <Card>
          <CardHeader>
            <CardTitle>Authentication</CardTitle>
            <CardDescription>
              Register or login to persist your personal collection.
            </CardDescription>
          </CardHeader>
          <CardContent className="flex gap-3">
            <Button asChild>
              <a href="/register">Register</a>
            </Button>
            <Button asChild variant="outline">
              <a href="/login">Login</a>
            </Button>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
