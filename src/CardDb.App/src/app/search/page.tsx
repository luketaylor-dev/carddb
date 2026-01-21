"use client";

import { useMemo, useState } from "react";
import {
  lookupCardById,
  lookupCardByName,
  addUserCard,
  CardDetails,
  CardPrint,
} from "@/lib/api-client";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";

type SearchMode = "name" | "id";

export default function SearchPage() {
  const [mode, setMode] = useState<SearchMode>("name");
  const [query, setQuery] = useState("");
  const [card, setCard] = useState<CardDetails | null>(null);
  const [selectedPrint, setSelectedPrint] = useState<CardPrint | null>(null);
  const [quantity, setQuantity] = useState(1);
  const [status, setStatus] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const handleLookup = async () => {
    setStatus(null);
    setCard(null);
    setSelectedPrint(null);
    setIsLoading(true);

    try {
      const result = mode === "name" ? await lookupCardByName(query) : await lookupCardById(query);
      setCard(result);
      setStatus("Card loaded.");
    } catch (error) {
      setStatus("No card found or API error.");
    } finally {
      setIsLoading(false);
    }
  };

  const handleSubmit = (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (!isLoading && query.trim().length > 0) {
      void handleLookup();
    }
  };

  const handleKeyDown = (event: React.KeyboardEvent<HTMLInputElement>) => {
    if (event.key === "Enter") {
      event.preventDefault();
      if (!isLoading && query.trim().length > 0) {
        void handleLookup();
      }
    }
  };

  const handleAdd = async () => {
    if (!card) {
      return;
    }

    setStatus(null);
    try {
      await addUserCard(card.id, selectedPrint?.id ?? null, quantity);
      setStatus("Card added to your collection.");
    } catch (error) {
      setStatus("Failed to add card. Are you logged in?");
    }
  };

  const attributeLine = useMemo(() => {
    if (!card?.yugiohDetails) {
      return null;
    }

    const parts = [
      card.yugiohDetails.attribute,
      card.yugiohDetails.race,
      card.yugiohDetails.type,
    ].filter(Boolean);

    return parts.join(" • ");
  }, [card?.yugiohDetails]);

  return (
    <div className="flex flex-col gap-6">
      <Card>
        <CardHeader>
          <CardTitle>Search cards</CardTitle>
          <CardDescription>Fetch a card by name or by 8-digit id.</CardDescription>
        </CardHeader>
        <CardContent className="flex flex-col gap-4">
          <form className="flex flex-col gap-4" onSubmit={handleSubmit}>
            <Tabs value={mode} onValueChange={(value) => setMode(value as SearchMode)}>
              <TabsList>
                <TabsTrigger value="name">Name</TabsTrigger>
                <TabsTrigger value="id">Id</TabsTrigger>
              </TabsList>
              <TabsContent value="name" className="mt-4">
                <Input
                  placeholder="Dark Magician"
                  value={query}
                  onChange={(event) => setQuery(event.target.value)}
                  onKeyDown={handleKeyDown}
                />
              </TabsContent>
              <TabsContent value="id" className="mt-4">
                <Input
                  placeholder="46986414"
                  value={query}
                  onChange={(event) => setQuery(event.target.value)}
                  onKeyDown={handleKeyDown}
                />
              </TabsContent>
            </Tabs>
            <Button
              type="submit"
              disabled={isLoading || query.trim().length === 0}
              onClick={() => void handleLookup()}
            >
              {isLoading ? "Loading..." : "Lookup"}
            </Button>
            {status && <p className="text-sm text-muted-foreground">{status}</p>}
          </form>
        </CardContent>
      </Card>

      {card && (
        <Card>
          <CardHeader>
            <CardTitle>{card.name}</CardTitle>
            <CardDescription>{attributeLine}</CardDescription>
          </CardHeader>
          <CardContent className="flex flex-col gap-4">
            {card.imageUrl && (
              <div className="max-w-xs">
                <img
                  src={card.imageUrl}
                  alt={card.name}
                  className="w-full rounded-md border"
                />
              </div>
            )}
            <p className="text-sm text-muted-foreground">{card.description}</p>
            {card.prints.length > 0 && (
              <div>
                <p className="mb-2 text-sm font-medium">Available prints</p>
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Set</TableHead>
                      <TableHead>Code</TableHead>
                      <TableHead>Rarity</TableHead>
                      <TableHead>Price</TableHead>
                      <TableHead></TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {card.prints.map((print) => (
                      <TableRow key={print.id}>
                        <TableCell>{print.setName}</TableCell>
                        <TableCell>{print.setCode}</TableCell>
                        <TableCell>{print.rarity ?? "-"}</TableCell>
                        <TableCell>{print.price ? `$${print.price}` : "-"}</TableCell>
                        <TableCell>
                          <Button
                            size="sm"
                            variant={selectedPrint?.id === print.id ? "default" : "outline"}
                            onClick={() => setSelectedPrint(print)}
                          >
                            {selectedPrint?.id === print.id ? "Selected" : "Select"}
                          </Button>
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </div>
            )}
            <div className="flex flex-col gap-3 sm:flex-row sm:items-center">
              <Input
                type="number"
                min={1}
                value={quantity}
                onChange={(event) => setQuantity(Number(event.target.value))}
                className="sm:max-w-[120px]"
              />
              <Button onClick={handleAdd}>Add to collection</Button>
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
