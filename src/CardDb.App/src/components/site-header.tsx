"use client";

import { useAuthStatus } from "@/lib/use-auth-status";

export function SiteHeader() {
  const { isAuthenticated, isReady } = useAuthStatus();

  return (
    <header className="mb-8 flex flex-col gap-4 border-b pb-4 sm:flex-row sm:items-center sm:justify-between">
      <div>
        <p className="text-sm uppercase tracking-wide text-muted-foreground">
          CardDb
        </p>
        <h1 className="text-2xl font-semibold">Collection Dashboard</h1>
      </div>
      <nav className="flex flex-wrap gap-2 text-sm">
        <a className="text-primary hover:underline" href="/">
          Home
        </a>
        <a className="text-primary hover:underline" href="/search">
          Search
        </a>
        <a className="text-primary hover:underline" href="/collection">
          My Collection
        </a>
        {isReady && !isAuthenticated && (
          <>
            <a className="text-primary hover:underline" href="/login">
              Login
            </a>
            <a className="text-primary hover:underline" href="/register">
              Register
            </a>
          </>
        )}
      </nav>
    </header>
  );
}
