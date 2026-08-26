import type { Book } from "@/types/Book";
import type { BookRanking } from "@/types/BookRanking";
import type { Loan } from "@/types/Loan";

const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL;

if (!API_BASE_URL) {
  throw new Error("NEXT_PUBLIC_API_BASE_URL is not set");
}

export const getBooks = async (): Promise<Book[]> => {
  const response = await fetch(`${API_BASE_URL}/api/books`);

  if (!response.ok) {
    throw new Error("Failed to fetch books");
  }

  return (await response.json()) as Book[];
};

export const borrowBook = async (bookId: number): Promise<Loan> => {
  const response = await fetch(`${API_BASE_URL}/api/books/${bookId}/borrow`, {
    method: "POST",
  });

  if (!response.ok) {
    throw new Error("Failed to borrow book");
  }

  return (await response.json()) as Loan;
};

export const getPopularBooks = async (): Promise<BookRanking[]> => {
  const response = await fetch(`${API_BASE_URL}/api/books/popular`);

  if (!response.ok) {
    throw new Error("Failed to fetch popular books");
  }

  return (await response.json()) as BookRanking[];
};

export const getRecommendations = async (
  bookId: number,
): Promise<BookRanking[]> => {
  const response = await fetch(
    `${API_BASE_URL}/api/books/${bookId}/recommendations`,
  );

  if (!response.ok) {
    throw new Error("Failed to fetch recommendations");
  }

  return (await response.json()) as BookRanking[];
};
